using UnityEngine;

public class AiRecoveryBrain
{
    public float CalculateRecoverySteer(AiDriver.AiContext context)
    {
        Vector3 toLookahead = (context.LookaheadPoint - context.Position).normalized;

        float steer = Vector3.SignedAngle(context.Forward, toLookahead, Vector3.up);

        return Mathf.Clamp(-steer + Mathf.Sign(-steer), -1, 1f);
    }
}
