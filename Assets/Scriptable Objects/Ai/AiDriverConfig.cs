using UnityEngine;

[CreateAssetMenu(fileName = "AiDriverConfig", menuName = "Scriptable Objects/Ai/Ai Driver Config")]
public class AiDriverConfig : ScriptableObject
{
    [Header("Path Sampling")]
    public float minLookahead;
    public float maxLookahead;

    [Header("Steering")]
    [Range(0f, 1f)] public float lookaheadPointWeight; // how much it targets lookahead point
    [Range(0f, 1f)] public float pathForwardWeight; // how much it targets the path forward
    public float maxAngleError;
    public float inputResponsiveness;
    [Range(0f, 1f)] public float highSpeedInputReduction;

    [Header("Speed")]
    public float minBrakeAngle;
    public float maxBrakeAngle;
    public float minCornerSpeed;
    public float brakeThreshold;
    public float coastThreshold;

    [Header("Avoidance")]
    public LayerMask carLayer;
    [Range(0f, 1f)] public float avoidanceStrength;
    [Range(1f, 10f)] public float carAvoidanceRadius;

    //[Header("Behavior")]
}
