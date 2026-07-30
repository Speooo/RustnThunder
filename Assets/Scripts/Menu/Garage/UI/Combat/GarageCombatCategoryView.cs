using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GarageCombatCategoryView : MonoBehaviour
{
    [SerializeField] private GarageCombatUIManager manager;
    [SerializeField] private GarageCombatUIManager.GarageCombatState visibleIn;

    [SerializeField] private Selectable firstSelectedObject;

    private void Awake()
    {
        manager.OnGarageCombatStateChanged += OnStateChanged;

        if (visibleIn != GarageCombatUIManager.GarageCombatState.None)
            gameObject.SetActive(false);
    }

    private void OnStateChanged(GarageCombatUIManager.GarageCombatState state)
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
