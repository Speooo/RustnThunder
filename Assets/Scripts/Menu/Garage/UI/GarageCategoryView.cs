using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GarageCategoryView : MonoBehaviour
{
    [SerializeField] private GarageManager manager;
    [SerializeField] private GarageManager.GarageState visibleIn;

    [SerializeField] private Selectable firstSelectedObject;

    private void Awake()
    {
        manager.OnGarageStateChanged += OnStateChanged;

        if (visibleIn != GarageManager.GarageState.None)
            gameObject.SetActive(false);
    }

    private void OnStateChanged(GarageManager.GarageState state)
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

    private void OnEnable()
    {
        EventSystem.current.SetSelectedGameObject(firstSelectedObject.gameObject);
    }
}
