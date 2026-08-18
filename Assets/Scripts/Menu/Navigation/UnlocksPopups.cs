using System.Collections;
using UnityEngine;

public class UnlocksPopups : MonoBehaviour
{
    private void Start()
    {
        if (UnlocksMenuPopupQueue.newPartsUnlocked.Count > 0 || UnlocksMenuPopupQueue.newUpgrades.Count > 0)
            StartCoroutine(ShowNewUnlocks());
    }

    private IEnumerator ShowNewUnlocks()
    {
        yield return new WaitForSeconds(1f);

        Debug.Log($"New Parts: {UnlocksMenuPopupQueue.newPartsUnlocked.Count}.");
        Debug.Log($"New Upgrades: {UnlocksMenuPopupQueue.newUpgrades.Count}.");

        foreach (var part in UnlocksMenuPopupQueue.newPartsUnlocked)
        {
            bool confirmed = false;

            Debug.Log($"Unlocked new part {part}.");
            NotificationPopup.Instance.ShowPopup($"You have unlocked a new part: {part} !", () => confirmed = true);

            yield return new WaitUntil(() => confirmed);
        }

        foreach (var upgrade in UnlocksMenuPopupQueue.newUpgrades)
        {
            bool confirmed = false;

            Debug.Log($"Unlocked new part {upgrade.upgradeId}.");
            NotificationPopup.Instance.ShowPopup($"You have unlocked a new upgrade: {upgrade.upgradeId} !", () => confirmed = true);

            yield return new WaitUntil(() => confirmed);
        }

        Debug.Log("Unlock popups ran successfully.");

        UnlocksMenuPopupQueue.RemoveNewUnlocksQueue();
    }

    [ContextMenu("Force Show")]
    public void ForceShow()
    {
        NotificationPopup.Instance.gameObject.SetActive(true);
    }
}
