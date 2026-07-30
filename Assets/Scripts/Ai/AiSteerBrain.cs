using UnityEngine;

public class AiSteerBrain
{
    private AiDriverConfig config;
    private float currentSteer;
    private float maxCarSpeed;

    public void InitialiseSteer(float newMaxCarSpeed, AiDriverConfig newConfig)
    {
        maxCarSpeed = newMaxCarSpeed;
        config = newConfig;
    }

    public float CalculateSteer(AiDriver.AiContext context)
    {
        Vector3 toLookahead = (context.LookaheadPoint - context.Position).normalized;
        Vector3 pathForward = context.LookaheadForward.normalized;
        Vector3 desiredDirection = (toLookahead * config.lookaheadPointWeight + pathForward * config.pathForwardWeight).normalized;
        
        Vector3 flatForward = Vector3.ProjectOnPlane(context.Forward, Vector3.up).normalized;
        Vector3 flatDesired = Vector3.ProjectOnPlane(desiredDirection, Vector3.up).normalized;

        if (flatForward.sqrMagnitude < 0.01f || flatDesired.sqrMagnitude < 0.01f)
            return currentSteer;

        float signedAngle = Vector3.SignedAngle(flatForward, flatDesired, Vector3.up);

        float desiredSteer = Mathf.Clamp(signedAngle / config.maxAngleError, -1f, 1f);

        float speedT = Mathf.InverseLerp(0f, maxCarSpeed, context.Speed);
        float speedMultiplier = Mathf.Lerp(1f, config.highSpeedInputReduction, speedT);

        desiredSteer *= speedMultiplier;

        currentSteer = Mathf.MoveTowards(currentSteer, desiredSteer, config.inputResponsiveness * Time.deltaTime);

        return currentSteer;
    }
}
