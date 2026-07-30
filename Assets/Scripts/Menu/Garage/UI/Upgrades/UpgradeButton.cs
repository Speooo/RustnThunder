using UnityEngine;

public class UpgradeButton : MonoBehaviour
{
    [Header("Handler")]
    [SerializeField] private GarageUpgradesHandler handler;

    [Header("Upgrade")]
    [SerializeField] private CarStatModifier modifier;

    private void Awake()
    {
        UnityEngine.UI.Button button = GetComponent<UnityEngine.UI.Button>();

        if (modifier.tier == CarStatModifier.Tier.Tier1)
            return;

        if (!UnlocksManager.UpgradesUnlocked.TryGetValue(modifier.stat, out var value))
            button.interactable = false;
        else if (value < modifier.tier)
            button.interactable = false;

        //Debug.Log($"ID: {modifier.upgradeId}. " + $"Highest unlocked: {value}. " + $"Upgrade level: {modifier.tier}. " + $"Upgrade is locked? {value < modifier.tier}.");
    }

    public void UpdateButton()
    {
        handler.AddOrReplaceUpgrade(modifier);
    }
}
