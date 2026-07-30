using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CreateMatchCategoryView : MonoBehaviour
{
    [SerializeField] private CreateMatchMenuManager manager;
    [SerializeField] private CreateMatchMenuManager.MatchTypeState visibleIn;

    [SerializeField] private Selectable firstSelectedObject;

    private void Awake()
    {
        manager.OnMatchTypeStateChanged += OnMatchTypeStateChanged;

        if (visibleIn != CreateMatchMenuManager.MatchTypeState.None)
            gameObject.SetActive(false);
    }

    private void OnMatchTypeStateChanged(CreateMatchMenuManager.MatchTypeState newState)
    {
        if (newState == visibleIn)
        {
            gameObject.SetActive(true);
            EventSystem.current.SetSelectedGameObject(firstSelectedObject.gameObject);
        }
        else
            gameObject.SetActive(false);
    }
}
