using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PartButtonView : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text label;

    public bool IsUnlocked { get; private set; }

    public void BindPart(CarPartDefinition part, System.Action onClick)
    {
        UnlockedCheck(part.partId);

        if (label != null && IsUnlocked)
            label.text = part.displayName;
        else
            label.text = "";

        icon.sprite = part.icon;

        button.onClick.RemoveAllListeners();
        if (IsUnlocked)
            button.onClick.AddListener(() => onClick?.Invoke());
        else
            icon.color = Color.gray2;
    }

    public void BindWeapon(WeaponDefinition weapon, System.Action onClick)
    {
        if (label != null)
            label.text = weapon.displayName;

        icon.sprite = weapon.icon;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick?.Invoke());
    }

    private void UnlockedCheck(string id)
    {
        if (UnlocksManager.PartsUnlocked.Contains(id))
            IsUnlocked = true;
        else
            IsUnlocked = false;

        switch (id)
        {
            case "Body_Bulldog":
                IsUnlocked = true;
                break;

            case "Bonnet_Bulldog":
                IsUnlocked = true;
                break;

            case "Wheel_Bucket":
                IsUnlocked = true;
                break;
        }
    }
}
