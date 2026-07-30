using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GarageUpgradesCategoryView : MonoBehaviour
{
    [SerializeField] private GarageUpgradesUIManager manager;
    [SerializeField] private GarageUpgradesUIManager.GarageUpgradesState visibleIn;

    [SerializeField] private Selectable firstSelectedObject;

    private void Awake()
    {
        manager.OnGarageUpgradesStateChanged += OnStateChanged;

        if (visibleIn != GarageUpgradesUIManager.GarageUpgradesState.None)
            gameObject.SetActive(false);
    }

    private void OnStateChanged(GarageUpgradesUIManager.GarageUpgradesState state)
    {
        if (visibleIn == state)
        {
            gameObject.SetActive(true);
            EventSystem.current.SetSelectedGameObject(firstSelectedObject.gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
