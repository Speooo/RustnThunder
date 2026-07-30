using System.Collections;
using UnityEngine;

public class UnlocksPopups : MonoBehaviour
{
    [SerializeField] private NotificationPopup popup;

    private void Start()
    {
        if (UnlocksMenuPopupQueue.newPartsUnlocked.Count > 0 || UnlocksMenuPopupQueue.newUpgrades.Count > 0)
            StartCoroutine(ShowNewUnlocks());
    }

    private IEnumerator ShowNewUnlocks()
    {
        Debug.Log($"New Parts: {UnlocksMenuPopupQueue.newPartsUnlocked.Count}.");
        Debug.Log($"New Upgrades: {UnlocksMenuPopupQueue.newUpgrades.Count}.");

        foreach (var part in UnlocksMenuPopupQueue.newPartsUnlocked)
        {
            bool confirmed = false;

            popup.Show($"You have unlocked a new part: {part} !", () => confirmed = true);

            yield return new WaitUntil(() => confirmed);
        }

        foreach (var upgrade in UnlocksMenuPopupQueue.newUpgrades)
        {
            bool confirmed = false;

            popup.Show($"You have unlocked a new upgrade: {upgrade.upgradeId} !", () => confirmed = true);

            yield return new WaitUntil(() => confirmed);
        }

        Debug.Log("Unlock popups ran successfully.");

        UnlocksMenuPopupQueue.RemoveNewUnlocksQueue();
    }
}
