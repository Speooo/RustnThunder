using UnityEngine;

public class GarageCombatUIManager : MonoBehaviour
{
    public enum GarageCombatState
    {
        None,
        Weapons,
        Mods,
    }

    public event System.Action<GarageCombatState> OnGarageCombatStateChanged;

    private GarageCombatState currentState = GarageCombatState.None;

    public void SetState(GarageCombatState state)
    {
        if (currentState == state)
            return;

        currentState = state;
        OnGarageCombatStateChanged?.Invoke(currentState);
    }
    // used by back button in garage
    public void SetDefaultState()
    {
        SetState(GarageCombatState.None);
    }
}
