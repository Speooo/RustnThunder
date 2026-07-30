using Unity.Cinemachine;
using UnityEngine;

public class CarAudio : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource idleSource;
    [SerializeField] private AudioSource lowSource;
    [SerializeField] private AudioSource highSource;
    [SerializeField] private AudioSource tireSource;
    [SerializeField] private AudioSource groundImpactSource;

    [Header("Variables")]
    [SerializeField] private float rpmResponse;
    [SerializeField] private float throttleRpmBoost;
    [SerializeField] private float impactCooldown;

    [Header("Ranges")]
    [SerializeField] private Vector2 idlePitchRange = new Vector2(0.8f, 1.2f);
    [SerializeField] private Vector2 lowPitchRange = new Vector2(0.7f, 1.5f);
    [SerializeField] private Vector2 highPitchRange = new Vector2(0.8f, 2f);
    [SerializeField] private Vector2 tirePitchRange = new Vector2(0.5f, 0.8f);
    [SerializeField] private Vector2 impactPitchRange = new Vector2(0.8f, 1.2f);

    [Header("Definitions")]
    [SerializeField] private SoundDefinition carImpactDef;

    [Header("Impulses")]
    [SerializeField] private CinemachineImpulseSource groundImpactImpulse;
    [SerializeField] private CinemachineImpulseSource carImpactForwardImpulse;
    [SerializeField] private CinemachineImpulseSource carImpactLeftImpulse;
    [SerializeField] private CinemachineImpulseSource carImpactRightImpulse;

    private Rigidbody rb;
    private CarController controller;

    private float maxSpeed;
    private float masterVolume = 1f;
    private AudioLowPassFilter tireLowPass;

    private float currentRpm;
    private float targetRpm;
    private float currentTireGrip;
    private float targetTireGrip;
    private float speed01;
    private float throttle;

    private bool wasGrounded;

    private float impactCooldownTimer;


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        controller = GetComponent<CarController>();
        tireLowPass = tireSource.GetComponent<AudioLowPassFilter>();

        maxSpeed = controller.Stats.maxSpeed;
    }

    private void Start()
    {
        InitialiseSources();
        StartEngineLoops();
    }

    private void Update()
    {
        UpdateSfxCooldowns();

        UpdateVehicleData();

        SimulateRpm();

        SimulateGrip();

        UpdatePitch();

        UpdateVolumes();
    }

    private void InitialiseSources()
    {
        ConfigureSource(idleSource);
        ConfigureSource(lowSource);
        ConfigureSource(highSource);
        ConfigureSource(tireSource);
    }

    private void ConfigureSource(AudioSource source)
    {
        source.loop = true;
        source.playOnAwake = false;

        source.spatialBlend = 1f;

        source.minDistance = 8f;
        source.maxDistance = 100f;

        source.priority = 100;
    }

    private void StartEngineLoops()
    {
        if (!idleSource.isPlaying)
            idleSource.Play();

        if (!lowSource.isPlaying)
            lowSource.Play();

        if (!highSource.isPlaying)
            highSource.Play();

        if (!tireSource.isPlaying)
            tireSource.Play();
    }

    private void UpdateVehicleData()
    {
        float speed = rb.linearVelocity.magnitude;

        speed01 = Mathf.Clamp01(speed / maxSpeed);

        throttle = controller.Input.GetInput().Throttle;
    }

    private void SimulateRpm()
    {
        targetRpm = speed01;

        targetRpm += throttle * throttleRpmBoost;

        targetRpm = Mathf.Clamp01(targetRpm);

        currentRpm = Mathf.Lerp(currentRpm, targetRpm, rpmResponse * Time.deltaTime);
    }

    private void SimulateGrip()
    {
        targetTireGrip = 0f;
        targetTireGrip += speed01 * 0.06f;
        targetTireGrip += Mathf.Abs((controller.CurrentSteerAngle / controller.Stats.maxSteerAngle)) * speed01;
        targetTireGrip += controller.IsDrifting ? 0.5f : 0f;
        targetTireGrip += Mathf.Abs(throttle) * (1f - speed01);

        if (!controller.IsGrounded)
        {
            currentTireGrip = 0f;
            targetTireGrip = 0f;
            wasGrounded = false;
        }

        if (!wasGrounded && controller.IsGrounded)
        {
            if (rb.linearVelocity.y > -1f) return;

            groundImpactSource.pitch = Mathf.Lerp(impactPitchRange.x, impactPitchRange.y, speed01);
            groundImpactSource.volume = Mathf.Lerp(0.5f, 0.7f, speed01);
            groundImpactSource.Play();

            if (groundImpactImpulse != null)
                groundImpactImpulse.GenerateImpulse();

            wasGrounded = true;
        }

        currentTireGrip = Mathf.Lerp(currentTireGrip, Mathf.Clamp01(targetTireGrip), rpmResponse * Time.deltaTime);

        tireLowPass.cutoffFrequency = Mathf.Lerp(1500f, 18000f, currentTireGrip);
    }

    private void UpdatePitch()
    {
        idleSource.pitch = Mathf.Lerp(idlePitchRange.x, idlePitchRange.y, currentRpm);
        lowSource.pitch = Mathf.Lerp(lowPitchRange.x, lowPitchRange.y, currentRpm);
        if (controller.IsGrounded)
            highSource.pitch = Mathf.Lerp(highPitchRange.x, highPitchRange.y, currentRpm);
        else
            highSource.pitch = 2.2f;
        tireSource.pitch = Mathf.Lerp(tirePitchRange.x, tirePitchRange.y, currentTireGrip);
    }

    private void UpdateVolumes()
    {
        idleSource.volume = (1f - currentRpm) * masterVolume * 0.5f;
        lowSource.volume = Mathf.Clamp01(1f - Mathf.Abs(currentRpm - 0.5f) * 2f) * 2f * masterVolume;
        highSource.volume = Mathf.Clamp01((currentRpm - 0.3f) * 1.4f) * masterVolume;
        tireSource.volume = currentTireGrip * 0.15f;
    }

    private void UpdateSfxCooldowns()
    {
        impactCooldownTimer -= Time.deltaTime;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (impactCooldownTimer < 0)
        {
            impactCooldownTimer = impactCooldown;

            AudioManager.PlayAtPosition(carImpactDef, transform.position);

            Vector3 dirToImpact = (collision.GetContact(0).point - transform.position).normalized;
            float dot = Vector3.Dot(transform.right, dirToImpact);

            if (groundImpactImpulse == null) return;

            if (dot < -0.32f)
                carImpactLeftImpulse.GenerateImpulse();
            else if (dot > 0.32f)
                carImpactRightImpulse.GenerateImpulse();
            else
                carImpactForwardImpulse.GenerateImpulse();
        }
    }
}
