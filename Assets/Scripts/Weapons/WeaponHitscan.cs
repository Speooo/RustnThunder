using System.Collections;
using UnityEngine;

public class WeaponHitscan : Weapon
{
    [SerializeField] private LineRenderer lr;

    public override void Fire(InputState input)
    {
        if (!isActiveAndEnabled) return;

        if (currentBullets <= 0) return;

        currentBullets--;

        base.Fire(input);

        Vector3 start = GetMuzzlePosition();
        Vector3 dir = GetFireDirection();

        StartCoroutine(PlayBulletTracer(start, start + dir * data.maxWeaponRange));

        if (!Physics.Raycast(start, dir, out RaycastHit hitInfo, data.maxWeaponRange, damageableLayer))
            return;

        if (!hitInfo.collider.TryGetComponent<IDamageable>(out IDamageable dmg))
            return;

        if (dmg is CarHitbox carHB && carHB.Car == weaponCarHealth)
            return;
        
        dmg.ApplyDamage(data.damagePerHit);
        dmg.ApplySpinLight();
    }

    private IEnumerator PlayBulletTracer(Vector3 start, Vector3 end)
    {
        lr.enabled = true;

        lr.SetPosition(0, start);
        lr.SetPosition(1, end);

        yield return new WaitForSeconds(0.02f); // flat amount that looks good as a tracer duration.

        lr.enabled = false;
    }
}
