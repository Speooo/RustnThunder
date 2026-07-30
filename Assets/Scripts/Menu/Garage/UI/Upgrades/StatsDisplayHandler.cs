using UnityEngine;

public class StatsDisplayHandler : MonoBehaviour
{
    [Header("Stat Benchmarks")]
    [SerializeField] private CarStats minStats;
    [SerializeField] private CarStats maxStats;

    private float minEngine;
    private float maxEngine;

    private float minTopSpeed;
    private float maxTopSpeed;

    private float minBrakes;
    private float maxBrakes;

    private float minSteering;
    private float maxSteering;

    private float minGrip;
    private float maxGrip;

    public enum Stat
    {
        Engine,
        TopSpeed,
        Brakes,
        Steering,
        Grip
    }

    private void Awake()
    {
        minEngine = minStats.maxMotorTorque;
        maxEngine = maxStats.maxMotorTorque;

        minTopSpeed = minStats.maxSpeed;
        maxTopSpeed = maxStats.maxSpeed;

        minBrakes = minStats.brakeTorque;
        maxBrakes = maxStats.brakeTorque;

        minSteering = minStats.steerResponsiveness;
        maxSteering = maxStats.steerResponsiveness;

        minGrip = minStats.tireGrip;
        maxGrip = maxStats.tireGrip;
    }

    public float ReturnValue(Stat stat, bool isMinimum)
    {
        switch (stat)
        {
            case Stat.Engine:
                return isMinimum ? minEngine : maxEngine;
            case Stat.TopSpeed:
                return isMinimum ? minTopSpeed : maxTopSpeed;
            case Stat.Brakes:
                return isMinimum ? minBrakes : maxBrakes;
            case Stat.Steering:
                return isMinimum ? minSteering : maxSteering;
            case Stat.Grip:
                return isMinimum ? minGrip : maxGrip;
            default:
                Debug.LogError("No specified stat on ReturnMinValue.");
                return 0f;
        }
    }
}
