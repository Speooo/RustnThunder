using System.Collections.Generic;
using UnityEngine;

public class UnlocksHandler : MonoBehaviour
{
    [SerializeField] private PartDatabase parts;
    [SerializeField] private UpgradeDatabase upgrades;

    private void OnEnable()
    {
        if (MatchManager.Instance == null)
        {
            Debug.Log("no match manager instance");
            return;
        }
        MatchManager.Instance.OnPhaseChanged += OnPhaseChanged;
    }

    private void OnDisable()
    {
        MatchManager.Instance.OnPhaseChanged -= OnPhaseChanged;
    }

    private void OnPhaseChanged(MatchManager.MatchPhase phase)
    {
        if (phase == MatchManager.MatchPhase.Finished)
        {
            CarDriver player = null;
            
            foreach (var driver in MatchManager.Instance.Drivers)
            {
                if (!driver.IsPlayer)
                    continue;
                
                player = driver;
            }

            if (player != null && player.FinishPlace == 1)
            {
                HandleUnlocks();
                Debug.Log("Handle unlocks successfully ran.");
            }
            else
            {
                Debug.Log("Couldnt find player or player was not first.");

                if (player != null)
                    Debug.Log(player.FinishPlace);
            }
        }
    }

    private void HandleUnlocks()
    {
        UpdateHighestLevel();
        UnlockNewPart();
        UnlockNewPart();
        UnlockNewUpgrade();
        UnlockNewUpgrade();

        SaveSystem.Save();
    }

    private void UpdateHighestLevel()
    {
        int mapIndex = MatchSettings.MapIndex;
        int difficulty = MatchSettings.Difficulty;

        if (UnlocksManager.TryAddNewMapBeaten(mapIndex, difficulty))
            Debug.Log($"Progressed maps beaten. New map beaten: {mapIndex}. Difficulty: {difficulty}.");
        else
            Debug.Log($"Failed to progress maps beaten. Map beaten: {mapIndex}. Difficulty: {difficulty}.");
    }

    private void UnlockNewPart()
    {
        List<CarPartDefinition> lockedParts = new();

        foreach (var part in parts.GetFullList())
        {
            if (UnlocksManager.PartsUnlocked.Contains(part.partId))
                continue;

            lockedParts.Add(part);
        }

        int index = Random.Range(0, lockedParts.Count);
        CarPartDefinition selected = lockedParts[index];

        if (UnlocksManager.TryAddNewPartUnlocked(selected.partId))
            Debug.Log($"Successfully unlocked new part:{selected.partId}.");
        else
            Debug.Log("The part was already acquired. Error claiming part.");
    }

    private void UnlockNewUpgrade()
    {
        int upgradeTier = MatchSettings.Difficulty < 3 ? 2 : 3;

        IReadOnlyList<CarStatModifier> tiers = upgrades.GetList(upgradeTier);

        List<CarStatModifier> lockedUpgrades = new();

        foreach (var upgrade in tiers)
        {
            if (UnlocksManager.UpgradesUnlocked.ContainsKey(upgrade.stat) && UnlocksManager.UpgradesUnlocked.TryGetValue(upgrade.stat, out CarStatModifier.Tier tier) && tier == upgrade.tier)
            {
                Debug.Log($"upgrades unlocked already has {upgrade.upgradeId}.");
                continue;
            }

            lockedUpgrades.Add(upgrade);
        }

        if (lockedUpgrades.Count < 1)
            return;

        int index = Random.Range(0, lockedUpgrades.Count);

        CarStatModifier selected = lockedUpgrades[index];

        if (UnlocksManager.TryAddNewUpgradeUnlocked(selected))
            Debug.Log($"Successfully unlocked new part:{selected.upgradeId}.");
        else
            Debug.Log("The part was already acquired. Error claiming upgrade.");
    }
}
