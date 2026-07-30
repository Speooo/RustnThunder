using System.Collections;
using UnityEngine;

public class HeliCombat : MonoBehaviour
{
    [SerializeField] private float attackCooldown;

    [Header("Missile")]
    [SerializeField] private GameObject missilePrefab;
    [SerializeField] private float missileSpeed;
    [SerializeField] private float missleMass;
    [SerializeField] private float missileDelay;
    [SerializeField] private float missileDownAngle;
    [SerializeField] private ParticleSystem[] missileShootVfx;

    [Header("Machine Gun")]
    [SerializeField] private int gunDamage;
    [SerializeField] private float gunFireRate;
    [SerializeField] private float gunFireAmount;
    [SerializeField] private float gunDistance;
    [SerializeField] private ParticleSystem[] gunShootVfx;

    [Header("References")]
    [SerializeField] private Transform[] shootPoints;
    [SerializeField] private Collider[] colliders;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private LayerMask damageableLayer;

    [Header("Special Effects")]
    [SerializeField] private AudioSource audioSource;

    private float cooldownTimer;
    private bool isAttacking;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        cooldownTimer = attackCooldown;
    }

    private void Update()
    {
        if (!isAttacking)
            cooldownTimer -= Time.deltaTime;

        if (cooldownTimer < 0)
        {
            isAttacking = true;
            cooldownTimer = attackCooldown;
            ExecuteRandomAttack();
        }
    }

    private void ExecuteRandomAttack()
    {
        int random = Random.Range(0, 2);

        switch (random)
        {
            case 0: StartCoroutine(ShootMissiles());
                break;
            case 1: StartCoroutine(ShootMachineGun());
                break;
        }
    }

    private IEnumerator ShootMissiles()
    {
        missileShootVfx[0].Play();

        GameObject mis1 = Instantiate(missilePrefab, shootPoints[0].position, shootPoints[0].rotation);
        mis1.GetComponent<Projectile>().InitialiseProjectile(null, Vector3.zero, missileSpeed, missleMass, (transform.forward + Vector3.down * 0.15f).normalized, colliders);

        yield return new WaitForSeconds(0.5f);

        missileShootVfx[1].Play();

        GameObject mis2 = Instantiate(missilePrefab, shootPoints[1].position, shootPoints[1].rotation);
        mis2.GetComponent<Projectile>().InitialiseProjectile(null, Vector3.zero, missileSpeed, missleMass, (transform.forward + Vector3.down * 0.15f).normalized, colliders);

        isAttacking = false;
    }

    private IEnumerator ShootMachineGun()
    {
        audioSource.Play();

        for (int i = 0; i < gunFireAmount; i++)
        {
            yield return FireGunBarrel(0);
            yield return new WaitForSeconds(gunFireRate);

            yield return FireGunBarrel(1);
            yield return new WaitForSeconds(gunFireRate);
        }

        isAttacking = false;
    }

    private IEnumerator FireGunBarrel(int index)
    {
        RaycastHit hitInfo;
        
        gunShootVfx[index].Play();

        lineRenderer.enabled = true;
        lineRenderer.SetPosition(0, shootPoints[index].position);
        lineRenderer.SetPosition(1, shootPoints[index].position + transform.forward * gunDistance);

        if (Physics.SphereCast(shootPoints[index].position, 1f, transform.forward, out hitInfo, gunDistance, damageableLayer))
        {
            if (hitInfo.collider.TryGetComponent<IDamageable>(out var dmg))
            {
                dmg.ApplyDamage(gunDamage);
                dmg.ApplySpinLight();
            }
        }

        yield return new WaitForSeconds(0.02f);

        lineRenderer.enabled = false;
    }
}
