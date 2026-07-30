using UnityEngine;

public class CarStatsRuntime
{
    public float maxMotorTorque;

    public float maxSpeed;

    public float steerResponsiveness;

    public float brakeTorque;

    public float tireGrip;

    public CarStatsRuntime(CarStats baseStats)
    {
        maxMotorTorque = baseStats.maxMotorTorque;

        maxSpeed = baseStats.maxSpeed;

        steerResponsiveness = baseStats.steerResponsiveness;

        brakeTorque = baseStats.brakeTorque;

        tireGrip = baseStats.tireGrip;
    }
}
