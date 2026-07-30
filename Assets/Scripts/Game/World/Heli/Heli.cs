using System.Collections.Generic;
using UnityEngine;

public class Heli : MonoBehaviour
{
    [SerializeField] private float spawnTime;
    [SerializeField] private float checkTimeInterval;
    [SerializeField] private float predictionTime;
    [SerializeField] private float forwardDistance;
    [SerializeField] private float heightDistance;
    [SerializeField] private float maxSpeed;
    [SerializeField] private float acceleration;
    [SerializeField] private float rotationSpeed;
    [SerializeField] private float verticalStrength;
    [SerializeField] private float verticalDamping;

    private Rigidbody rb;
    private Transform target;
    private Rigidbody targetRb;
    private float checkTimer;

    private IReadOnlyList<CarDriver> drivers;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        
        HandleSetup();
    }

    private void Start()
    {
        RaceProgressManager.Instance.OnDriverFinished += OnDriverFinished;
    }

    private void FixedUpdate()
    {
        if (drivers == null)
        {
            HandleSetup();
            return;
        }

        spawnTime -= Time.fixedDeltaTime;
        if (spawnTime > 0)
            return;

        HandleTargetAcquisition();
        HandleMovement();
    }

    private void HandleSetup()
    {
        if (MatchManager.Instance != null && MatchManager.Instance.Drivers != null)
            drivers = MatchManager.Instance.Drivers;
    }

    private void HandleTargetAcquisition()
    {
        checkTimer -= Time.fixedDeltaTime;

        if (checkTimer <= 0)
        {
            CarDriver best = drivers[0];

            for (int i = 0; i < drivers.Count; i++)
            {
                CarDriver current = drivers[i];

                bool moreLaps = current.CurrentLap > best.CurrentLap;
                bool sameLapsButFurtherAhead = current.CurrentLap == best.CurrentLap && current.ClosestGuideIndex > best.ClosestGuideIndex;

                if (moreLaps || sameLapsButFurtherAhead)
                    best = current;
            }

            target = best.Car.transform;
            targetRb = best.Car.Rb;

            checkTimer = checkTimeInterval;
        }
    }

    private void HandleMovement()
    {
        Vector3 predictedPos = target.position
            + targetRb.linearVelocity * predictionTime;

        Vector3 desiredPos = predictedPos
            + target.forward * forwardDistance
            + Vector3.up * heightDistance;

        Vector3 toDesired = desiredPos - transform.position;

        Vector3 desiredHorizontalVelocity = new Vector3(toDesired.x, 0f, toDesired.z).normalized * maxSpeed;
        desiredHorizontalVelocity += new Vector3(targetRb.linearVelocity.x, 0f, targetRb.linearVelocity.z) * 0.8f;

        float heightError = desiredPos.y - transform.position.y;
        float liftForce = heightError * verticalStrength;
        liftForce -= rb.linearVelocity.y * verticalDamping;

        Vector3 steering = desiredHorizontalVelocity - rb.linearVelocity;
        steering.y = liftForce;
        steering = Vector3.ClampMagnitude(steering, acceleration);

        rb.AddForce(steering, ForceMode.Acceleration);

        Vector3 lookDir = target.position - transform.position;
        Quaternion targetRot = Quaternion.LookRotation(lookDir);

        Quaternion newRot = Quaternion.Slerp(
            transform.rotation,
            targetRot,
            Time.fixedDeltaTime * rotationSpeed);

        rb.MoveRotation(newRot);
    }

    private void OnDriverFinished(CarDriver driver)
    {
        RaceProgressManager.Instance.OnDriverFinished -= OnDriverFinished;
        Destroy(this.gameObject);
    }
}
