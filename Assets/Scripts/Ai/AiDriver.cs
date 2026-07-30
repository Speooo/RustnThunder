using UnityEngine;

public class AiDriver : MonoBehaviour, ICarInputSource
{
    [SerializeField] private AiDriverConfig config;

    [SerializeField] private Collider[] hitboxes;

    [SerializeField] private bool debugEnabled;

    private Rigidbody rb;
    private CarController controller;
    private WeaponController weaponController;

    private AiPathSampler pathSampler;
    private AiSteerBrain steerBrain;
    private AiAvoidanceBrain avoidanceBrain;
    private AiThrottleBrain throttleBrain;
    private AiRecoveryBrain recoveryBrain;
    private AiWeaponsBrain weaponsBrain;

    private SplineGuideAsset guide;

    public bool IsInputLocked => inputLocked;
    public void SetInputLocked(bool locked) => inputLocked = locked;
    private bool inputLocked = true;

    private bool recovering = false;
    private bool checkingRecovery = false;
    private float recoveryDuration;
    private float recoveryCheckTimer;
    private Vector3 recoveryCheckPosition;

    private Collider currentTarget;
    private float targetCheckTimer;
    private float targetCheckInterval = 1f;

    public InputState GetInput() => current;
    private InputState current;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        controller = GetComponent<CarController>();
        weaponController = GetComponent<WeaponController>();
        pathSampler = new();
        steerBrain = new();
        avoidanceBrain = new();
        throttleBrain = new();
        recoveryBrain = new();
        weaponsBrain = new();
    }

    public void SetPath(SplineGuideAsset newGuide, int index)
    {
        guide = newGuide;

        pathSampler.InitialisePath(guide.points, index);
        steerBrain.InitialiseSteer(controller.Stats.maxSpeed, config);
        throttleBrain.InitialiseThrottle(controller.Stats.maxSpeed, config);
        avoidanceBrain.InitialiseAvoidance(config, hitboxes);
        weaponsBrain.InitialiseWeaponsBrain(weaponController.Weapon.Data, transform, weaponController.Friendly);
    }

    public void ResetPath(int index)
    {
        pathSampler.ResetPath(index);

        recovering = false;
        recoveryDuration = 0f;
        recoveryCheckTimer = 0f;
        checkingRecovery = false;
    }

    private void FixedUpdate()
    {
        if (inputLocked || guide == null)
        {
            current = default;
            return;
        }
        
        AiContext context = BuildContext();

        if (debugEnabled)
        {
            Debug.DrawLine(context.Position, context.NearestPathPoint, Color.yellow); // closest point
            Debug.DrawLine(context.Position, context.LookaheadPoint, Color.cyan); // lookahead point
            Debug.DrawRay(context.LookaheadPoint, context.LookaheadForward * 3f, Color.green); // forward direction
        }

        float steerPath = steerBrain.CalculateSteer(context);
        float steerAvoid = avoidanceBrain.CalculateSteerAvoid(context); //Debug.Log(steerAvoid);
        float steer = steerPath + steerAvoid * config.avoidanceStrength;

        float throttle = throttleBrain.CalculateThrottle(context); //Debug.Log(throttle);
        
        // recovery
        CheckStatus(context, throttle);
        if (recovering && recoveryDuration < 3f)
        {
            recoveryDuration += Time.fixedDeltaTime;

            throttle = -1;
            steer = recoveryBrain.CalculateRecoverySteer(context);
        }
        else
        {
            recovering = false;
            recoveryDuration = 0f;
        }

        // combat
        targetCheckTimer += Time.fixedDeltaTime;
        if (targetCheckTimer > targetCheckInterval)
        {
            if (weaponsBrain.TryFindTarget(out Collider target))
                currentTarget = target;
            else
                currentTarget = null;

            targetCheckTimer = 0f;
        }

        bool pFire = currentTarget != null ? true : false;
        
        // compute InputState
        current = new InputState(throttle, steer, false, false, pFire, false);
    }

    private void CheckStatus(AiContext context, float desiredThrottle)
    {
        if (context.Speed < 3 && !recovering)
        {
            if (!checkingRecovery)
            {
                recoveryCheckPosition = context.Position;
                checkingRecovery = true;
            }

            recoveryCheckTimer += Time.fixedDeltaTime;

            if (recoveryCheckTimer > 1f && desiredThrottle > 0.5f && (recoveryCheckPosition - context.Position).sqrMagnitude < 0.05f)
            {
                recovering = true;
            }
            else if (recoveryCheckTimer > 1.5f)
            {
                recoveryCheckPosition = context.Position;
            }
        }
        else
        {
            recoveryCheckTimer = 0f;
            checkingRecovery = false;
        }
    }

    private AiContext BuildContext()
    {
        Vector3 position = transform.position;
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;
        Vector3 velocity = rb.linearVelocity;
        float speed = velocity.magnitude;

        pathSampler.UpdateNearestIndex(position);
        int nearestIndex = pathSampler.CurrentNearestIndex;

        float lookaheadDistance = Mathf.Lerp(config.minLookahead, config.maxLookahead, Mathf.InverseLerp(0f, controller.Stats.maxSpeed, speed));

        int lookaheadIndex = pathSampler.GetLookaheadIndex(nearestIndex, lookaheadDistance);

        Vector3 nearestPoint = pathSampler.GetPoint(nearestIndex);
        Vector3 nearestForward = pathSampler.GetForward(nearestIndex);

        Vector3 lookaheadPoint = pathSampler.GetPoint(lookaheadIndex);
        Vector3 lookaheadForward = pathSampler.GetForward(lookaheadIndex);

        return new AiContext
        {
            Position = position,
            Forward = forward,
            Right = right,
            Velocity = velocity,
            Speed = speed,

            NearestPathIndex = nearestIndex,
            LookaheadPathIndex = lookaheadIndex,

            NearestPathPoint = nearestPoint,
            NearestPathForward = nearestForward,

            LookaheadPoint = lookaheadPoint,
            LookaheadForward = lookaheadForward,
            LookaheadDistance = lookaheadDistance,

            Up = transform.up,
            Rotation = transform.rotation,
        };
    }

    public struct AiContext
    {
        public Vector3 Position;
        public Vector3 Forward;
        public Vector3 Right;
        public Vector3 Velocity;
        public float Speed;

        public int NearestPathIndex;
        public int LookaheadPathIndex;

        public Vector3 NearestPathPoint;
        public Vector3 NearestPathForward;

        public Vector3 LookaheadPoint;
        public Vector3 LookaheadForward;
        public float LookaheadDistance;

        public Vector3 Up;
        public Quaternion Rotation;
    }
}
