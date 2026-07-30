using UnityEngine;

[CreateAssetMenu(fileName = "new CarStats", menuName = "Scriptable Objects/Car/Car Stats")]
public class CarStats : ScriptableObject
{
    [Header("Engine")]
    public float maxMotorTorque;
    public AnimationCurve torqueCurve;
    public float maxSpeed;

    [Header("Steering")]
    public float maxSteerAngle;
    public float steerResponsiveness;

    [Header("Braking")]
    public float brakeTorque;

    [Header("Grip")]
    public float tireGrip;
}
