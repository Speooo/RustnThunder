using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    [SerializeField] protected WeaponData data;
    [SerializeField] protected ParticleSystem muzzleFlash;

    [SerializeField] protected AudioEmitter emitter;

    public WeaponData Data => data;

    public bool CanFire => cooldown <= 0;

    public Transform CurrentTarget { get; private set; }

    public event System.Action<Transform> OnTargetAcquired;
    public event System.Action OnTargetLost;

    protected CarHealth weaponCarHealth;
    protected Collider[] ownedColliders;
    protected WeaponAutoTargeting autoTargeting = new();

    protected LayerMask damageableLayer;
    protected WeaponMuzzles muzzles;
    protected int currentMuzzleIndex = 0;

    protected float cooldown;
    protected float autoTargetingCooldown = 1f;
    protected float autoTargetingTimer;

    protected int currentBullets = 0;

    protected virtual void Awake()
    {
        muzzles = GetComponent<WeaponMuzzles>();
        damageableLayer = LayerMask.GetMask("Damageable Layer");
        ownedColliders = transform.root.GetComponentsInChildren<Collider>(true);
        autoTargeting.Initialise(ownedColliders, data.maxWeaponRange, damageableLayer);

        cooldown = 0.5f;
    }

    public virtual void Tick(float dT)
    {
        cooldown -= dT;

        if (data.autoTargeting)
        {
            autoTargetingTimer -= dT;

            if (autoTargetingTimer < 0)
            {
                bool wasNull = CurrentTarget == null;

                CurrentTarget = autoTargeting.GetClosestTargetInFront(transform.position, transform.forward);

                if (!wasNull && CurrentTarget == null)
                    OnTargetLost?.Invoke();
                else if (CurrentTarget != null)
                    OnTargetAcquired?.Invoke(CurrentTarget);

                autoTargetingTimer = autoTargetingCooldown;
            }
        }
    }

    public virtual void Fire(InputState input)
    {
        cooldown = 1f / data.fireRate;
        currentMuzzleIndex++;
        currentMuzzleIndex %= muzzles.Muzzles.Length;
        
        PlayShootEffects();
    }

    protected virtual Vector3 GetFireDirection()
    {
        Vector3 targeting = CurrentTarget == null ? transform.forward : (CurrentTarget.position - transform.position).normalized;
        Vector2 offset = Random.insideUnitCircle * data.spreadDegrees;

        Vector3 dir = Quaternion.AngleAxis(offset.x, transform.up) * Quaternion.AngleAxis(offset.y, transform.right) * targeting;

        return dir;
    }

    protected Vector3 GetMuzzlePosition()
    {
        return muzzles.Muzzles[currentMuzzleIndex].position;
    }

    protected void PlayShootEffects()
    {
        muzzleFlash.transform.position = GetMuzzlePosition();
        muzzleFlash.Play();

        emitter.Play(data.shootSfx);
    }

    public void LinkCarToWeapon(CarHealth car)
    {
        weaponCarHealth = car;
    }

    public void ReceiveAmmo()
    {
        currentBullets = data.maxBullets;
    }

    public void ReceiveInfiniteAmmo()
    {
        currentBullets = 9999;
    }

    //public void HandleRotation(Vector3 aimDir)
    //{
    //    if (!manual || aimDir.sqrMagnitude < 0.01f) return;

    //    Vector3 camForwardLocal = transform.root.InverseTransformDirection(aimDir);

    //    camForwardLocal = Vector3.ProjectOnPlane(camForwardLocal, Vector3.up);

    //    transform.localRotation = Quaternion.LookRotation(camForwardLocal);
    //}
}
