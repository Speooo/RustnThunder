using UnityEngine;
using System.Collections.Generic;

public static class UnlocksMenuPopupQueue
{
    public static List<string> newPartsUnlocked = new();
    public static List<CarStatModifier> newUpgrades = new();

    public static void AddNewPart(string id)
    {
        if (newPartsUnlocked.Contains(id))
        {
            Debug.Log("Couldn't add part to popup queue. Its already added.");
            return;
        }

        newPartsUnlocked.Add(id);
        Debug.Log("Added part to popup queue.");
    }

    public static void AddNewUpgrade(CarStatModifier upgrade)
    {
        if (newUpgrades.Contains(upgrade))
        {
            Debug.Log("Couldn't add upgrade to popup queue. Its already added.");
            return;
        }

        newUpgrades.Add(upgrade);
        Debug.Log("Added upgrade to popup queue.");
    }

    public static void RemoveNewUnlocksQueue()
    {
        newPartsUnlocked.Clear();
        newUpgrades.Clear();
    }
}
