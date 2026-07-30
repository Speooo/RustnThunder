using UnityEngine;
using UnityEngine.UI;

public class GarageUpgradesCategorySelector : MonoBehaviour
{
    [SerializeField] private GarageUpgradesUIManager manager;
    [SerializeField] private GarageUpgradesUIManager.GarageUpgradesState visibleIn;
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void ChangeToState()
    {
        manager.SetState(visibleIn);
    }
}
