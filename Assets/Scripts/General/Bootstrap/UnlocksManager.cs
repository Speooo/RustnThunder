using System.Collections.Generic;

public static class UnlocksManager
{
    public static int CampaignLevelReached { get; private set; } = 0;
    public static List<string> PartsUnlocked { get; private set; } = new();
    public static Dictionary<CarStatModifier.Stat, CarStatModifier.Tier> UpgradesUnlocked { get; private set; } = new();

    public static void Initialise()
    {
        PullMapsBeaten(SaveSystem.CurrentSave.campaignLevelReached);
        PullPartsUnlocked(SaveSystem.CurrentSave.partsUnlocked);
        PullUpgradesUnlocked(SaveSystem.CurrentSave.upgradesUnlocked);

        //foreach (var part in UnlocksManager.PartsUnlocked)
        //{
        //    Debug.Log($"Unlocked part from save: {part}");
        //}

        //foreach (var upgrade in UnlocksManager.UpgradesUnlocked)
        //{
        //    Debug.Log($"Unlocked upgrade from save: {upgrade}");
        //}
    }

    private static void AddUnlockToMenuPopupQueue(string unlock)
    {
        UnlocksMenuPopupQueue.AddNewPart(unlock);
    }

    private static void AddUnlockToMenuPopupQueue(CarStatModifier unlock)
    {
        UnlocksMenuPopupQueue.AddNewUpgrade(unlock);
    }

    public static void PullMapsBeaten(int levelReached)
    {
        CampaignLevelReached = levelReached;
    }

    public static void PullPartsUnlocked(List<string> partsUnlocked)
    {
        if (partsUnlocked.Count == 0) return;

        PartsUnlocked = partsUnlocked;
    }

    public static void PullUpgradesUnlocked(List<UpgradeUnlock> upgradesUnlocked)
    {
        if (upgradesUnlocked.Count == 0) return;

        for (int i = 0; i < upgradesUnlocked.Count; i++)
        {
            CarStatModifier.Stat key = upgradesUnlocked[i].upgradeStat;

            UpgradesUnlocked[key] = upgradesUnlocked[i].upgradeTier;
        }
    }

    public static bool TryUpdateHighestLevel(int level)
    {
        if (level <= CampaignLevelReached) return false;

        CampaignLevelReached = level;
        return true;
    }

    public static bool TryAddNewPartUnlocked(string part)
    {
        if (PartsUnlocked.Contains(part))
            return false;

        PartsUnlocked.Add(part);

        SaveSystem.CurrentSave.partsUnlocked = new(PartsUnlocked);

        AddUnlockToMenuPopupQueue(part);

        return true;
    }

    public static bool TryAddNewUpgradeUnlocked(CarStatModifier newUpgrade)
    {
        if (UpgradesUnlocked.TryGetValue(newUpgrade.stat, out var tier))
        {
            if (tier >= newUpgrade.tier)
                return false;

            UpgradesUnlocked[newUpgrade.stat] = newUpgrade.tier;

            foreach (var upgrade in SaveSystem.CurrentSave.upgradesUnlocked)
            {
                if (upgrade.upgradeStat != newUpgrade.stat) continue;

                upgrade.upgradeTier = newUpgrade.tier;
                break;
            }

            AddUnlockToMenuPopupQueue(newUpgrade);

            return true;
        }
        else
        {
            UpgradesUnlocked[newUpgrade.stat] = newUpgrade.tier;

            foreach (var upgrade in SaveSystem.CurrentSave.upgradesUnlocked)
            {
                if (upgrade.upgradeStat != newUpgrade.stat) continue;

                UnityEngine.Debug.LogError("Upgrade was not in unlock handler but exists in save file.");
                return false;
            }

            UpgradeUnlock newUpgradeToAdd = new();
            newUpgradeToAdd.upgradeStat = newUpgrade.stat;
            newUpgradeToAdd.upgradeTier = newUpgrade.tier;
            SaveSystem.CurrentSave.upgradesUnlocked.Add(newUpgradeToAdd);

            AddUnlockToMenuPopupQueue(newUpgrade);

            return true;
        }
    }
}
