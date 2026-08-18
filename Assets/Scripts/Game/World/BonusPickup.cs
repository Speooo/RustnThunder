using System.Collections;
using UnityEngine;

public class BonusPickup : MonoBehaviour
{
    [Header("Type")]
    [SerializeField] private PickupType type;

    [Header("Effects")]
    [SerializeField] private GameObject ammoEffect;
    [SerializeField] private GameObject boostEffect;
    [SerializeField] private GameObject healthEffect;
    [SerializeField] private GameObject deathEffect;
    [SerializeField] private GameObject mysteryEffect;

    private const float SpawnCooldown = 5f;
    private bool isAvailable;
    private bool randomBase = false;

    private enum PickupType
    {
        Random,
        Ammo,
        Boost,
        Health,
        Death,
        //Mystery
    }

    private void Awake()
    {
        if (type == PickupType.Random)
        {
            randomBase = true;
            var random = Random.Range(1, 5); // 6 with mystery
            type = (PickupType)random;
        }

        SetAvailable(true);
    }

    private void InitialisePickup()
    {
        if (randomBase)
        {
            var random = Random.Range(1, 5); // 6 with mystery
            type = (PickupType)random;
        }

        SetAvailable(true);
    }

    private IEnumerator BeginRespawnCooldown()
    {
        yield return new WaitForSeconds(SpawnCooldown);

        InitialisePickup();
    }

    private void AmmoTrigger(WeaponController weapon)
    {
        weapon.Weapon.ReceiveAmmo();
    }

    private void BoostTrigger(CarController car)
    {
        car.StartBoost();
    }

    private void HealthTrigger(CarHealth health)
    {
        health.Heal();
    }

    private void DeathTrigger(CarHealth health)
    {
        health.Die();
    }

    // private void MysteryTrigger()
    // {
    //     // future content
    // }

    private void SetAvailable(bool isEnabled)
    {
        isAvailable = isEnabled;

        switch (type)
        {
            case PickupType.Ammo:
                ammoEffect.SetActive(isEnabled);
                break;

            case PickupType.Boost:
                boostEffect.SetActive(isEnabled);
                break;

            case PickupType.Health:
                healthEffect.SetActive(isEnabled);
                break;

            case PickupType.Death:
                deathEffect.SetActive(isEnabled);
                break;

            //case PickupType.Mystery:
            //    mysteryEffect.SetActive(enabled);
            //    break;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isAvailable) return;

        Transform root = other.transform.root;

        switch (type)
        {
            case PickupType.Ammo:
                if (root.TryGetComponent<WeaponController>(out var weapon))
                    AmmoTrigger(weapon);
                break;

            case PickupType.Boost:
                if (root.TryGetComponent<CarController>(out var car))
                    BoostTrigger(car);
                break;

            case PickupType.Health:
                if (root.TryGetComponent<CarHealth>(out var health))
                    HealthTrigger(health);
                break;

            case PickupType.Death:
                if (root.TryGetComponent<CarHealth>(out var health2))
                    DeathTrigger(health2);
                break;

            //case PickupType.Mystery:
            //    MysteryTrigger();
            //    break;
        }

        SetAvailable(false);
        StartCoroutine(BeginRespawnCooldown());
    }
}
