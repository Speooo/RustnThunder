using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private CarStats baseStats;
    [SerializeField] private float antiRollForce = 8000f;
    [SerializeField] private float rollingResistance = 5000f;
    [SerializeField] private float downforce = 80f;

    [Header("Wheel Colliders")]
    [SerializeField] private WheelCollider frontLeft;
    [SerializeField] private WheelCollider frontRight;
    [SerializeField] private WheelCollider rearLeft;
    [SerializeField] private WheelCollider rearRight;

    [Header("Boost")]
    [SerializeField] private float boostForce = 30000f;
    [SerializeField] private float boostMaxSpeedMultiplier = 1.5f;
    [SerializeField] private float boostDuration = 1f;

    [Header("Drift")]
    [SerializeField] private float driftSteerBoost = 1.3f;
    [SerializeField] private float driftStiffness = 1.3f;

    [Header("Camera")]
    [SerializeField] private Transform cameraTarget;

    // getters
    public CarDriver Driver { get; private set; }
    public ICarInputSource Input => input;
    public CarStats Stats => baseStats;
    public Transform CameraTarget => cameraTarget;
    public Rigidbody Rb => rb;
    public bool IsDrifting => isDrifting;
    public bool IsGrounded => groundedWheels >= 2;
    public float CurrentSteerAngle => currentSteerAngle;

    // components
    private Rigidbody rb;
    private ICarInputSource input;
    private CarWheelVisualHandler wheelVisual;
    private CarStatsRuntime stats;


    // variables
    private float currentSteerAngle;

    private int groundedWheels;
    private float airborneTimer;
    private bool isAirborne;
    private bool wasGrounded;

    private float boostTimer;
    private bool isBoosting;
    private float boostMaxSpeed;

    private bool isDrifting;
    private float currentRearStiffness;
    private float defaultStiffness;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        wheelVisual = GetComponent<CarWheelVisualHandler>();
    }

    private void Start()
    {
        if (input == null)
        {
            input = PlayerInputCarControl.Instance;
            input.SetInputLocked(false);
            CameraController.Instance.Initialise(cameraTarget, rb);
            CameraController.Instance.TransitionToGameCam();
        }

        if (MatchManager.Instance == null)
        {
            ConfigureCarStats();
        }
    }

    public void InitialiseCarController(ICarInputSource inputSource)
    {
        input = inputSource;
        
        bool isPlayer = ReferenceEquals(inputSource, PlayerInputCarControl.Instance);
        if (!isPlayer)
            return;

        CameraController.Instance.Initialise(cameraTarget, rb);
    }

    public void AssignWheelPositions(Vector3 fl, Vector3 fr, Vector3 rl, Vector3 rr)
    {
        float offset = 0.15f;
        Vector3 right = transform.right;

        frontLeft.transform.position = fl - right * offset;
        frontRight.transform.position = fr + right * offset;
        rearLeft.transform.position = rl - right * offset;
        rearRight.transform.position = rr + right * offset;
    }

    public void SetDriver(CarDriver driver)
    {
        Driver = driver;
    }

    private void OnDisable()
    {
        rb.linearDamping = 1f;
        rb.angularDamping = 2f;
        currentSteerAngle = 0f;
    }

    private void FixedUpdate()
    {
        SimulateVehicle(input.GetInput());

        wheelVisual.ApplyWheelVisuals(frontLeft, frontRight, rearLeft, rearRight);
    }

    // --------------------------
    // Steering
    // --------------------------
    private void HandleSteering(InputState input)
    {
        float speed = rb.linearVelocity.magnitude;
        float speedFactor = speed / stats.maxSpeed;

        float steerLimit = Mathf.Lerp(baseStats.maxSteerAngle, baseStats.maxSteerAngle * 0.5f, speedFactor);

        // drifting
        if (isDrifting)
            steerLimit *= driftSteerBoost;

        float targetAngle = input.Steer * steerLimit;

        currentSteerAngle = Mathf.Lerp(currentSteerAngle, targetAngle, stats.steerResponsiveness * Time.fixedDeltaTime);

        frontLeft.steerAngle = currentSteerAngle;
        frontRight.steerAngle = currentSteerAngle;
    }

    // --------------------------
    // Motor
    // --------------------------
    private void HandleMotorAndBrakes(float throttle)
    {
        float forwardSpeed = Vector3.Dot(rb.linearVelocity, transform.forward);

        if (Mathf.Abs(throttle) < 0.1f)
        {
            SetBrakeTorque(0f);
            rearLeft.motorTorque = 0f;
            rearRight.motorTorque = 0f;
            return;
        }

        bool isMoving = Mathf.Abs(forwardSpeed) > 1f;

        bool inputOpposesMotion = isMoving && Mathf.Sign(forwardSpeed) != Mathf.Sign(throttle);
        float steerFactor = 0f;

        if (inputOpposesMotion)
        {
            float brake01 = Mathf.Abs(throttle);
            float brakeForce = brake01 * stats.brakeTorque;

            SetBrakeTorque(brakeForce);

            rearLeft.motorTorque = 0f;
            rearRight.motorTorque = 0f;
        }
        else
        {
            SetBrakeTorque(0f);

            float speedPercent = Mathf.Abs(forwardSpeed) / stats.maxSpeed;
            float torqueMultiplier = baseStats.torqueCurve.Evaluate(speedPercent);
            torqueMultiplier = forwardSpeed < 0f ? torqueMultiplier * 0.3f : torqueMultiplier;

            steerFactor = Mathf.Abs(currentSteerAngle) / baseStats.maxSteerAngle;
            float steerTorqueReduction = Mathf.Lerp(1f, 0.4f, steerFactor);

            float torque = throttle * stats.maxMotorTorque * torqueMultiplier * steerTorqueReduction;

            rearLeft.motorTorque = torque;
            rearRight.motorTorque = torque;
        }

        bool grounded = IsGrounded;

        if (grounded && isDrifting)
        {
            wheelVisual.ApplyDriftVfx(1);
        }
        else if (grounded)
        {
            wheelVisual.ApplyDriftVfx(steerFactor);
        }
        else
        {
            wheelVisual.ApplyDriftVfx(0);
        }
    }

    // --------------------------
    // Car Setup
    // --------------------------
    [ContextMenu("Rebuild Car Stats")]
    public void ConfigureCarStats()
    {
        stats = new CarStatsRuntime(baseStats);

        CarUpgrades upgrades = GetComponent<CarUpgrades>();
        foreach (CarStatModifier modifier in upgrades.Upgrades)
        {
            switch (modifier.stat)
            {
                case CarStatModifier.Stat.Engine:
                    stats.maxMotorTorque += modifier.value;
                    break;
                case CarStatModifier.Stat.TopSpeed:
                    stats.maxSpeed += modifier.value;
                    break;
                case CarStatModifier.Stat.Steering:
                    stats.steerResponsiveness += modifier.value;
                    break;
                case CarStatModifier.Stat.Brakes:
                    stats.brakeTorque += modifier.value;
                    break;
                case CarStatModifier.Stat.TireGrip:
                    stats.tireGrip += modifier.value;
                    break;
            }
        }

        boostMaxSpeed = 10f + stats.maxSpeed * boostMaxSpeedMultiplier;
        defaultStiffness = stats.tireGrip;
        currentRearStiffness = defaultStiffness;

        SetGrip(frontLeft);
        SetGrip(frontRight);
        SetGrip(rearLeft);
        SetGrip(rearRight);
    }

    private void SetGrip(WheelCollider wheel)
    {
        WheelFrictionCurve forward = wheel.forwardFriction;
        WheelFrictionCurve sideways = wheel.sidewaysFriction;

        forward.stiffness = stats.tireGrip;
        sideways.stiffness = stats.tireGrip;

        wheel.forwardFriction = forward;
        wheel.sidewaysFriction = sideways;
    }

    private void SetBrakeTorque(float torque)
    {
        frontLeft.brakeTorque = torque;
        frontRight.brakeTorque = torque;
        rearLeft.brakeTorque = torque;
        rearRight.brakeTorque = torque;
    }

    private void ApplyAntiRoll(WheelCollider left, WheelCollider right)
    {
        WheelHit hit;
        float travelLeft = 1.0f;
        float travelRight = 1.0f;

        bool groundedLeft = left.GetGroundHit(out hit);
        if (groundedLeft)
            travelLeft = (-left.transform.InverseTransformPoint(hit.point).y - left.radius) / left.suspensionDistance;

        bool groundedRight = right.GetGroundHit(out hit);
        if (groundedRight)
            travelRight = (-right.transform.InverseTransformPoint(hit.point).y - right.radius) / right.suspensionDistance;

        float antiRoll = (travelLeft - travelRight) * antiRollForce;

        if (groundedLeft)
            rb.AddForceAtPosition(left.transform.up * -antiRoll, left.transform.position);

        if (groundedRight)
            rb.AddForceAtPosition(right.transform.up * antiRoll, right.transform.position);
    }

    private void ApplyRollingResistance(InputState input)
    {
        //if (isDrifting) return;

        float speed = rb.linearVelocity.magnitude;

        if (speed > stats.maxSpeed || Mathf.Abs(input.Throttle) < 0.1f)
        {
            Vector3 resistance = -rb.linearVelocity.normalized * rollingResistance;
            rb.AddForce(resistance);
        }
    }

    private void ApplyYawStability()
    {
        float speed = rb.linearVelocity.magnitude;

        if (speed < 5f) return;

        float baseStability = 10f;
        float stability = isDrifting ? baseStability * 0.3f : baseStability;

        float yaw = rb.angularVelocity.y;

        rb.AddTorque(Vector3.up * -yaw * stability, ForceMode.Acceleration);
    }

    public void StartBoost()
    {
        isBoosting = true;
        boostTimer = boostDuration;
    }

    private void HandleBoost()
    {
        if (!isBoosting) return;

        boostTimer -= Time.fixedDeltaTime;

        if (boostTimer <= 0f)
        {
            isBoosting = false;
            return;
        }

        if (rb.linearVelocity.magnitude < boostMaxSpeed)
        {
            rb.AddForce(transform.forward * boostForce);
        }
    }

    private void HandleDrift(InputState input)
    {
        isDrifting = input.Handbrake;

        Vector3 velocity = rb.linearVelocity;

        float targetRearDrifting = isDrifting || isAirborne ? driftStiffness : defaultStiffness;
        float gripSpeed = isDrifting ? 10f : 1f;

        currentRearStiffness = Mathf.Lerp(currentRearStiffness, targetRearDrifting, gripSpeed * Time.fixedDeltaTime);

        SetRearGrip(currentRearStiffness);

        if (isDrifting && velocity.magnitude < 10)
        {
            rb.AddForce(-velocity * 2f, ForceMode.Acceleration);
        }
    }

    private void SetRearGrip(float stiffness)
    {
        WheelFrictionCurve curve;

        curve = rearLeft.sidewaysFriction;
        curve.stiffness = stiffness;
        rearLeft.sidewaysFriction = curve;

        curve = rearRight.sidewaysFriction;
        curve.stiffness = stiffness;
        rearRight.sidewaysFriction = curve;
    }

    private void HandleAirborne()
    {
        groundedWheels = (frontLeft.isGrounded ? 1 : 0) + (frontRight.isGrounded ? 1 : 0) + (rearLeft.isGrounded ? 1 : 0) + (rearRight.isGrounded ? 1 : 0);

        bool grounded = IsGrounded;

        // airborne stabiliser
        if (groundedWheels <= 2)
        {
            rb.angularVelocity *= 0.97f;
        }

        // airborne timer
        if (grounded)
            airborneTimer = 0f;
        else
            airborneTimer += Time.fixedDeltaTime;

        bool wasAirborne = isAirborne;
        isAirborne = airborneTimer > 0.5f;

        bool justLanded = grounded && !wasGrounded;

        // land stabliser
        if (justLanded && wasAirborne)
        {
            rb.angularVelocity *= 0.4f;

            Vector3 localVel = transform.InverseTransformDirection(rb.linearVelocity);
            localVel.x *= 0.5f;

            rb.linearVelocity = transform.TransformDirection(localVel);
        }

        wasGrounded = grounded;
    }

    private void SimulateVehicle(InputState input)
    {
        if (!isBoosting && input.Boost)
        {
            StartBoost();
        }

        HandleAirborne();
        HandleDrift(input);
        HandleSteering(input);
        HandleMotorAndBrakes(input.Throttle);
        HandleBoost();
        ApplyAntiRoll(frontLeft, frontRight);
        ApplyAntiRoll(rearLeft, rearRight);
        ApplyRollingResistance(input);
        ApplyYawStability();

        rb.AddForce(Vector3.down * downforce * rb.linearVelocity.magnitude); // downforce
    }


    //private void OnDrawGizmos()
    //{
    //    if (!frontLeft || !frontRight || !rearLeft || !rearRight) return;

    //    DrawWheelDebug(frontLeft);
    //    DrawWheelDebug(frontRight);
    //    DrawWheelDebug(rearLeft);
    //    DrawWheelDebug(rearRight);
    //}

    //private void DrawWheelDebug(WheelCollider w)
    //{
    //    // Wheel pose (where Unity thinks the wheel is)
    //    w.GetWorldPose(out var pos, out var rot);

    //    // Draw wheel center + radius
    //    Gizmos.DrawWireSphere(pos, w.radius);

    //    // Draw suspension line (from wheel collider center downward)
    //    Vector3 origin = w.transform.position;
    //    Vector3 down = -w.transform.up;
    //    Gizmos.DrawLine(origin, origin + down * (w.suspensionDistance + w.radius));

    //    // Contact point if grounded
    //    if (w.GetGroundHit(out var hit))
    //    {
    //        Gizmos.DrawWireSphere(hit.point, 0.08f);
    //        Gizmos.DrawLine(hit.point, hit.point + hit.normal * 0.5f);
    //    }
    //}
}