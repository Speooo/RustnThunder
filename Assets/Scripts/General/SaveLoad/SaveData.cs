using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public int saveVersion = SaveSystem.CurrentSaveVersion;

    public PlayerGameSettings settings = new();
    public CarRecipe activeCarRecipe = new();

    public List<HighestLevelsBeaten> highestLevelsBeaten = new();
    public List<string> partsUnlocked = new();
    public List<UpgradeUnlock> upgradesUnlocked = new();
}

[Serializable]
public class UpgradeUnlock
{
    public CarStatModifier.Stat upgradeStat;
    public CarStatModifier.Tier upgradeTier;
}

[Serializable]
public class HighestLevelsBeaten
{
    public int map;
    public int difficulty;
}
