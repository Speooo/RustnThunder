using UnityEngine;

public class WeaponProjectile : Weapon
{
    private GameObject prefab;
    private float speed;
    private float mass;
    private float upwardDegreesOffset;

    private Rigidbody rb;

    protected override void Awake()
    {
        base.Awake();

        if (data is ProjectileWeaponData pData)
        {
            prefab = pData.projectilePrefab;
            speed = pData.speed;
            mass = pData.mass;
            upwardDegreesOffset = pData.upwardDegreesOffset;
        }

        rb = transform.root.GetComponent<Rigidbody>();
    }

    public override void Fire(InputState input)
    {
        if (currentBullets <= 0) return;

        currentBullets--;

        base.Fire(input);

        Vector3 start = GetMuzzlePosition();
        Vector3 dir = transform.forward;
        Quaternion rot = transform.rotation;

        GameObject projectile = Instantiate(prefab, start, rot);
        Projectile p = projectile.GetComponent<Projectile>();

        if (upwardDegreesOffset > 0)
        {
            Vector3 baseDir = Vector3.ProjectOnPlane(dir, Vector3.up).normalized;

            Vector3 right = Vector3.Cross(baseDir, Vector3.up).normalized;
            if (right.sqrMagnitude < 0.001f)
                right = transform.right;

            dir = Quaternion.AngleAxis(upwardDegreesOffset, right) * baseDir;
        }

        p.InitialiseProjectile(weaponCarHealth, rb.linearVelocity, speed, mass, dir, ownedColliders);
    }
}
