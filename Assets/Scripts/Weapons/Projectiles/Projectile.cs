using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private int damageAmount;
    [SerializeField] private LayerMask damageableLayer;
    [SerializeField] private GameObject hitVfxGO;
    [SerializeField] private bool isExplosive;
    [SerializeField] private bool isStoppedOnHit;
    [SerializeField] private float explosionRadius;
    [SerializeField] private SoundDefinition hitSfx;

    private Rigidbody rb;
    private Object friendly;
    private Collider pCol;
    private bool hasHit;

    private Collider[] hitColliders = new Collider[10];


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        pCol = GetComponent<Collider>();
    }

    public void InitialiseProjectile(Object owner, Vector3 carVelocity, float speed, float mass, Vector3 direction, Collider[] colliders)
    {
        StartCoroutine(ProjectileLifetimeDestroy());

        if (mass <= 0)
            rb.useGravity = false;

        friendly = owner;
        rb.mass = mass;
        rb.linearVelocity = direction.normalized * speed + carVelocity;

        foreach (Collider col in colliders)
        {
            Physics.IgnoreCollision(pCol, col);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasHit) return;

        pCol.enabled = false;
        hasHit = true;
        OnHitCollider(collision.collider);

        if (!isStoppedOnHit) return;
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;
    }

    private void OnHitCollider(Collider hit)
    {
        hitVfxGO.SetActive(true);
        AudioManager.PlayAtPosition(hitSfx, transform.position);
        
        if (isExplosive)
        {
            int hitsCount = Physics.OverlapSphereNonAlloc(transform.position, explosionRadius, hitColliders, damageableLayer);

            for (int i = 0; i < hitsCount; i++)
            {
                Collider col = hitColliders[i];
                if (col == null) 
                    continue;
                
                if (!col.TryGetComponent<IDamageable>(out IDamageable hBox))
                    continue;
                
                if (hBox.DamageOwner == friendly)
                    continue;
                
                hBox.ApplyDamage(damageAmount);
                hBox.ApplySpinHeavy();
            }
        }
        else
        {
            if (hit.TryGetComponent<CarHitbox>(out CarHitbox hBox))
            {
                hBox.ApplyDamage(damageAmount);
                hBox.ApplySpinLight();
            }
        }
    }

    private IEnumerator ProjectileLifetimeDestroy()
    {
        yield return new WaitForSeconds(4f);

        Destroy(this.gameObject);
    }
}
