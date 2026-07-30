using System.Collections.Generic;
using System.Diagnostics;

public static class UnlocksManager
{
    public static int CampaignLevelReached { get; private set; }
    public static List<string> PartsUnlocked { get; private set; } = new();
    public static Dictionary<CarStatModifier.Stat, CarStatModifier.Tier> UpgradesUnlocked { get; private set; } = new();
    public static Dictionary<int, int> MapDifficultiesBeaten { get; private set; } = new();

    private static void AddUnlockToMenuPopupQueue(string unlock)
    {
        UnlocksMenuPopupQueue.AddNewPart(unlock);
    }

    private static void AddUnlockToMenuPopupQueue(CarStatModifier unlock)
    {
        UnlocksMenuPopupQueue.AddNewUpgrade(unlock);
    }

    public static void PullMapsBeaten(List<HighestLevelsBeaten> levelsBeaten)
    {
        if (levelsBeaten.Count == 0) return;

        bool mapError = false;

        foreach (var level in levelsBeaten)
        {
            if (level.map == 0)
                mapError = true;            

            MapDifficultiesBeaten[level.map] = level.difficulty;
        }

        if (mapError)
        {
            for (int i = 0; i < SaveSystem.CurrentSave.highestLevelsBeaten.Count; i++)
            {
                if (SaveSystem.CurrentSave.highestLevelsBeaten[i].map == 0)
                {
                    SaveSystem.CurrentSave.highestLevelsBeaten.RemoveAt(i);
                    MapDifficultiesBeaten.Remove(0);
                    SaveSystem.Save();
                    UnityEngine.Debug.Log("Map 0 exists again. Deleted.");
                }
            }
        }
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

    public static bool TryAddNewMapBeaten(int mapIndex, int difficultyIndex)
    {
        if (mapIndex == 0)
        {
            UnityEngine.Debug.LogError("Aborted map unlock update. Map index was 0.");
            return false;
        }

        if (MapDifficultiesBeaten.TryGetValue(mapIndex, out var d))
        {
            if (d < difficultyIndex)
            {
                MapDifficultiesBeaten[mapIndex] = difficultyIndex;

                foreach (var level in SaveSystem.CurrentSave.highestLevelsBeaten)
                {
                    if (level.map == mapIndex)
                    {
                        level.difficulty = difficultyIndex;
                    }
                }

                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            MapDifficultiesBeaten[mapIndex] = difficultyIndex;

            HighestLevelsBeaten level = new();
            level.map = mapIndex;
            level.difficulty = difficultyIndex;

            SaveSystem.CurrentSave.highestLevelsBeaten.Add(level);

            return true;
        }
    }
}
