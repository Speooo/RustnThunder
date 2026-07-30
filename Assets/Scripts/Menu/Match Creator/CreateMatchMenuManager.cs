using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CreateMatchMenuManager : MonoBehaviour
{
    [SerializeField] private Selectable quickMatchButton;

    public event System.Action<MatchTypeState> OnMatchTypeStateChanged;

    public enum MatchTypeState
    {
        None,
        QuickMatch,
        Campaign
    }

    private MatchTypeState currentMatchType = MatchTypeState.None;

    public void SetMatchTypeState(MatchTypeState type)
    {
        if (currentMatchType == type) return;

        currentMatchType = type;
        OnMatchTypeStateChanged?.Invoke(currentMatchType);
    }

    public void SetDefaultState()
    {
        currentMatchType = MatchTypeState.None;
        EventSystem.current.SetSelectedGameObject(quickMatchButton.gameObject);
    }

    private void OnEnable()
    {
        SetDefaultState();
    }
}
