using System;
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

    private float spawnCooldown = 5f;
    private bool isAvailable;

    private enum PickupType
    {
        Random,
        Ammo,
        Boost,
        Health,
        Death,
        Mystery
    }

    private void Awake()
    {
        if (type == PickupType.Random)
        {
            int random = UnityEngine.Random.Range(1, 6);
            type = (PickupType)random;
        }

        SetAvailable(true);
    }

    private IEnumerator BeginRespawnCooldown()
    {
        yield return new WaitForSeconds(spawnCooldown);

        SetAvailable(true);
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

    private void MysteryTrigger()
    {
        // future content
    }

    private void SetAvailable(bool enabled)
    {
        isAvailable = enabled;

        switch (type)
        {
            case PickupType.Ammo:
                ammoEffect.SetActive(enabled);
                break;

            case PickupType.Boost:
                boostEffect.SetActive(enabled);
                break;

            case PickupType.Health:
                healthEffect.SetActive(enabled);
                break;

            case PickupType.Death:
                deathEffect.SetActive(enabled);
                break;

            case PickupType.Mystery:
                mysteryEffect.SetActive(enabled);
                break;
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

            case PickupType.Mystery:
                MysteryTrigger();
                break;
        }

        SetAvailable(false);
        StartCoroutine(BeginRespawnCooldown());
    }
}
