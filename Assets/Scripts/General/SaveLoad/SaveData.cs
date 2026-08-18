using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SaveData
{
    public string saveVersion = Application.version;
    public bool completedTutorial = false;

    public PlayerGameSettings settings = new();
    public CarRecipe activeCarRecipe = new();

    public int campaignLevelReached = 0;
    public List<string> partsUnlocked = new();
    public List<UpgradeUnlock> upgradesUnlocked = new();
}

[Serializable]
public class UpgradeUnlock
{
    public CarStatModifier.Stat upgradeStat;
    public CarStatModifier.Tier upgradeTier;
}
