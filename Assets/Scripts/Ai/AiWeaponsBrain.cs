using UnityEngine;

public class AiWeaponsBrain
{
    private WeaponData data;
    private CarHealth self;
    private Transform t;

    private Collider[] hits = new Collider[12];

    private float radius;
    private LayerMask damageableLayer;

    public void InitialiseWeaponsBrain(WeaponData d, Transform tf, CarHealth ch)
    {
        data = d;
        t = tf;
        self = ch;

        radius = data.maxRangeHint;
        damageableLayer = LayerMask.GetMask("Damageable Layer");
    }

    //public Vector3 CurrentAimTarget(Vector3 targetPos)
    //{
    //    return (targetPos - (t.position - new Vector3(0f, -1f, 0f))).normalized;
    //}

    public bool TryFindTarget(out Collider col)
    {
        col = null;

        int count = Physics.OverlapSphereNonAlloc(t.position, radius, hits, damageableLayer);

        for (int i = 0; i < count; i++)
        {
            if (hits[i] == null)
                continue;
            if (hits[i].TryGetComponent<CarHitbox>(out var hit) && hit.Car == self)
                continue;

            Vector3 dirToTarget = (hits[i].transform.position - t.position).normalized;
            float dot = Vector3.Dot(t.forward, dirToTarget);

            if (dot > 0.5f)
            {
                col = hits[i];
                return true;
            }
        }

        return false;
    }
}
