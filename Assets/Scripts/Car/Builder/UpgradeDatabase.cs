using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class UpgradeDatabase : MonoBehaviour
{
    [SerializeField] private List<CarStatModifier> allUpgrades;
    [SerializeField] private List<CarStatModifier> tier1Upgrades;
    [SerializeField] private List<CarStatModifier> tier2Upgrades;
    [SerializeField] private List<CarStatModifier> tier3Upgrades;

    private Dictionary<string, CarStatModifier> byId;

    private void Awake()
    {
        BuildIdLookup();
    }

    private void BuildIdLookup()
    {
        byId = new Dictionary<string, CarStatModifier>();

        for (int i = 0; i < allUpgrades.Count; i++)
        {
            CarStatModifier modifier = allUpgrades[i];

            if (modifier == null) continue;
            if (string.IsNullOrEmpty(modifier.upgradeId)) continue;
            
            byId[modifier.upgradeId] = modifier;
        }
    }

    public CarStatModifier GetById(string id)
    {
        if (byId == null)
            BuildIdLookup();

        if (string.IsNullOrEmpty(id)) return null;
        
        return byId[id];
    }

    public IReadOnlyList<CarStatModifier> GetList(int tier)
    {
        switch (tier)
        {
            case 0: return allUpgrades;
            case 1: return tier1Upgrades;
            case 2: return tier2Upgrades;
            case 3: return tier3Upgrades;

            default: return allUpgrades;
        }
    }

    public List<CarStatModifier> GetRandomUpgrades(int tier)
    {
        if (tier == 0) return null;

        List<CarStatModifier> selectedUpgrades = new();
        List<CarStatModifier> availableUpgrades = new(tier == 1 ? tier2Upgrades : tier3Upgrades);

        for (int i = 0; i < 6; i++)
        {
            if (availableUpgrades.Count < 1) continue;

            int random = Random.Range(0, availableUpgrades.Count);

            CarStatModifier selectedUpgrade = availableUpgrades[random];

            selectedUpgrades.Add(selectedUpgrade);
            //Debug.Log($"Added upgrade: {selectedUpgrade.upgradeId}");
            for (int j = availableUpgrades.Count - 1; j > 0; j--)
            {
                if (availableUpgrades[j].stat == selectedUpgrade.stat)
                    availableUpgrades.Remove(availableUpgrades[j]);
            }
        }
        
        return selectedUpgrades;
    }

    public CarStatModifier GetRandomUpgradeFromNextTier(int currentTier)
    {
        if (currentTier >= 2) return null;

        List<CarStatModifier> availableUpgrades = new(currentTier == 0 ? tier2Upgrades : tier3Upgrades);

        int random = Random.Range(0, availableUpgrades.Count);
        Debug.Log($"Bonus upgrade: {availableUpgrades[random].upgradeId}");
        return availableUpgrades[random];
    }
}
