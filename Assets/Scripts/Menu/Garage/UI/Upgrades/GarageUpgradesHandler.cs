using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GarageUpgradesHandler : MonoBehaviour
{
    [Header("Upgrade Database")]
    [SerializeField] private UpgradeDatabase database;

    [Header("Engine References")]
    [SerializeField] private float engineMinValue;
    [SerializeField] private float engineMaxValue;
    [SerializeField] private Image engineImageFill;

    [Header("Speed References")]
    [SerializeField] private float speedMinValue;
    [SerializeField] private float speedMaxValue;
    [SerializeField] private Image speedImageFill;

    [Header("Brakes References")]
    [SerializeField] private float brakesMinValue;
    [SerializeField] private float brakesMaxValue;
    [SerializeField] private Image brakesImageFill;

    [Header("Steering References")]
    [SerializeField] private float steeringMinValue;
    [SerializeField] private float steeringMaxValue;
    [SerializeField] private Image steeringImageFill;

    [Header("Grip References")]
    [SerializeField] private float gripMinValue;
    [SerializeField] private float gripMaxValue;
    [SerializeField] private Image gripImageFill;

    private List<CarStatModifier> currentModifiers;

    public void Initialise()
    {
        currentModifiers = new(database.GetList(1));

        if (SaveSystem.HasValidCarRecipe() && SaveSystem.HasAnyUpgrade())
        {
            Debug.Log("Save has valid recipe and existing upgrades.");
            foreach (Upgrade upgrade in SaveSystem.CurrentSave.activeCarRecipe.upgrades)
            {
                CarStatModifier modifier = database.GetById(upgrade.upgradeId);

                if (modifier == null) continue;
                if (currentModifiers.Contains(modifier)) continue;

                currentModifiers.Add(modifier); 
                //Debug.Log($"Added new mod {modifier.name} from recipe.");
            }
        }

        foreach (CarStatModifier modifier in currentModifiers)
        {
            UpdateDisplayStat(modifier);
        }
    }

    public void AddOrReplaceUpgrade(CarStatModifier modifier)
    {
        for (int i = 0; i < currentModifiers.Count; i++)
        {
            if (currentModifiers[i].stat == modifier.stat)
            {
                currentModifiers.RemoveAt(i);
            }
        }

        currentModifiers.Add(modifier);
        UpdateDisplayStat(modifier);
    }

    private bool HasSameStatModifier(CarStatModifier.Stat stat)
    {
        foreach (CarStatModifier modifier in currentModifiers)
        {
            if (modifier.stat == stat) return true;
        }

        return false;
    }

    public void ReloadUpgradesToRecipe()
    {
        if (SaveSystem.CurrentSave.activeCarRecipe.upgrades == null)
            SaveSystem.CurrentSave.activeCarRecipe.upgrades = new();
        else
            SaveSystem.CurrentSave.activeCarRecipe.upgrades.Clear();

        foreach (CarStatModifier modifier in currentModifiers)
        {
            Upgrade upgrade = new();

            upgrade.upgradeId = modifier.upgradeId;

            SaveSystem.CurrentSave.activeCarRecipe.upgrades.Add(upgrade); Debug.Log($"Added new upgrade to recipe: {upgrade.upgradeId}.");
        }
    }

    private void UpdateDisplayStat(CarStatModifier modifier)
    {
        Image image = null;
        float minValue = 0f;
        float maxValue = 0f;

        switch (modifier.stat)
        {
            case CarStatModifier.Stat.Engine:
                image = engineImageFill;
                minValue = engineMinValue;
                maxValue = engineMaxValue;
                break;

            case CarStatModifier.Stat.TopSpeed:
                image = speedImageFill;
                minValue = speedMinValue;
                maxValue = speedMaxValue;
                break;

            case CarStatModifier.Stat.Brakes:
                image = brakesImageFill;
                minValue = brakesMinValue;
                maxValue = brakesMaxValue;
                break;

            case CarStatModifier.Stat.Steering:
                image = steeringImageFill;
                minValue = steeringMinValue;
                maxValue = steeringMaxValue;
                break;

            case CarStatModifier.Stat.TireGrip:
                image = gripImageFill;
                minValue = gripMinValue;
                maxValue = gripMaxValue;
                break;
        }

        image.fillAmount = Mathf.InverseLerp(minValue, maxValue, modifier.value);
    }
}
