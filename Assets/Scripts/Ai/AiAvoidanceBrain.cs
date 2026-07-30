using UnityEngine;

public class AiAvoidanceBrain
{
    AiDriverConfig config;
    Collider[] hitboxes;

    public void InitialiseAvoidance(AiDriverConfig newConfig, Collider[] colliders)
    {
        config = newConfig;
        hitboxes = colliders;
    }

    public float CalculateSteerAvoid(AiDriver.AiContext context)
    {
        float offset = 0f;

        offset += CarAvoidance(context);
        // ADD OBSTACLE LAYER LATER offset += ObstacleAvoidance(context);

        return offset;
    }

    private float CarAvoidance(AiDriver.AiContext context)
    {
        float offset = 0f;

        Collider[] hits = Physics.OverlapSphere(context.Position, config.carAvoidanceRadius, config.carLayer);

        foreach (Collider hit in hits)
        {
            if (IsOwnCollider(hit))
                continue;

            Vector3 toCar = hit.transform.position - context.Position;
            
            float side = Vector3.Dot(toCar, context.Right);
            float forward = Vector3.Dot(toCar, context.Forward);

            if (forward > 0f)
            {
                float dist = toCar.magnitude;
                float strength = 1f - dist / config.carAvoidanceRadius;

                offset += Mathf.Sign(-side) * config.avoidanceStrength * strength;
            }
        }
        
        return offset;
    }

    private float ObstacleAvoidance(AiDriver.AiContext context)
    {
        float offset = 0f;

        Vector3 rayCastPosition = context.Position + context.Up;
        Vector3 forwardRight = Quaternion.AngleAxis(20, Vector3.up) * context.Forward;
        Vector3 forwardLeft = Quaternion.AngleAxis(-20, Vector3.up) * context.Forward;

        RaycastHit hit;

        float rayDist = 15f;

        if (Physics.Raycast(rayCastPosition, forwardLeft, out hit, rayDist))
        {
            float dist = hit.distance;
            float strength = 1f - dist / rayDist;

            offset -= 1f * config.avoidanceStrength * strength;
        }

        if (Physics.Raycast(rayCastPosition, forwardRight, out hit, rayDist))
        {
            float dist = hit.distance;
            float strength = 1f - dist / rayDist;

            offset += 1f * config.avoidanceStrength * strength;
        }

        return offset;
    }

    private bool IsOwnCollider(Collider collider)
    {
        foreach (Collider hitbox in hitboxes)
        {
            if (hitbox == collider)
                return true;
        }

        return false;
    }
}
