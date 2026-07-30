using System.Collections.Generic;
using UnityEngine;

public class WeaponAutoTargeting
{
    private readonly HashSet<Collider> self = new();

    private float range;
    private LayerMask targetLayer;

    private Collider[] hits = new Collider[10];

    public void Initialise(Collider[] selfColliders, float targetingRange, LayerMask layer)
    {
        foreach (Collider c in selfColliders)
        {
            self.Add(c);
        }

        range = targetingRange;
        targetLayer = layer;
    }

    public Transform GetClosestTargetInFront(Vector3 pos, Vector3 forward)
    {
        int hitAmount = Physics.OverlapSphereNonAlloc(pos, range, hits, targetLayer);

        if (hitAmount < 1) return null;
        
        Transform bestTarget = null;
        float bestScore = float.NegativeInfinity;

        for (int i = 0; i < hitAmount; i++)
        {
            Collider hit = hits[i];

            if (hit == null) continue;

            if (self.Contains(hit)) continue;
            
            Vector3 toTarget = hit.transform.root.position - pos;
            Vector3 dir = toTarget.normalized;
            float dist = toTarget.magnitude;

            float dot = Vector3.Dot(forward, dir);
            if (dot < 0) continue;
            
            float score = dot * range - dist;
            if (score > bestScore)
            {
                bestScore = score;
                bestTarget = hit.transform.root;
            }
        }
        
        return bestTarget;
    }
}
