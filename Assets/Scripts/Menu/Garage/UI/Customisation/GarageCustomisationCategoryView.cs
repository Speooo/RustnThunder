using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GarageCustomisationCategoryView : MonoBehaviour
{
    [SerializeField] private GarageCustomisationUIManager manager;
    [SerializeField] private GarageCustomisationUIManager.GarageCustomisationState visibleIn;

    [SerializeField] private Selectable firstSelectedObject;

    private void Awake()
    {
        manager.OnGarageCustomisationStateChanged += OnStateChanged;

        if (visibleIn != GarageCustomisationUIManager.GarageCustomisationState.None)
            gameObject.SetActive(false);
    }

    private void OnStateChanged(GarageCustomisationUIManager.GarageCustomisationState state)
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
