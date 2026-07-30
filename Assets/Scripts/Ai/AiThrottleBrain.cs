using UnityEngine;

public class AiThrottleBrain
{
    private AiDriverConfig config;
    private float maxCarSpeed;

    public void InitialiseThrottle(float newMaxCarSpeed, AiDriverConfig newConfig)
    {
        maxCarSpeed = newMaxCarSpeed;
        config = newConfig;
    }

    public float CalculateThrottle(AiDriver.AiContext context)
    {
        //Vector3 flatLookaheadForward = Vector3.ProjectOnPlane(context.LookaheadForward, context.Up).normalized;

        //float turnAngle = Vector3.Angle(context.Forward, flatLookaheadForward);

        //if (turnAngle < config.minBrakeAngle)
        //    return 1f;

        //float severity = Mathf.InverseLerp(config.minBrakeAngle, config.maxBrakeAngle, turnAngle);

        //float targetSpeed = Mathf.Lerp(maxCarSpeed, config.minCornerSpeed, severity);

        //float overspeed = context.Speed - targetSpeed;

        //if (overspeed > config.brakeThreshold)
        //    return -1f;

        //if (overspeed > config.coastThreshold)
        //    return 0f;

        //return 1f;


        Vector3 flatLookaheadForward = Vector3.ProjectOnPlane(context.LookaheadForward, context.Up).normalized;

        float turnAngle = Vector3.Angle(context.Forward, flatLookaheadForward);

        float speed01 = context.Speed / maxCarSpeed;

        float turnSeverity = Mathf.InverseLerp(config.minBrakeAngle, config.maxBrakeAngle, turnAngle);

        float throttle = 1f - 2f * turnSeverity * speed01;

        throttle = Mathf.Clamp(throttle, -1f, 1f);
        
        return throttle;
    }
}
