using UnityEngine;

public class GarageManager : MonoBehaviour
{
    public event System.Action<GarageState> OnGarageStateChanged;

    public enum GarageState
    {
        None,
        Customisation,
        Combat,
        Upgrades,
    }

    private GarageState currentState = GarageState.None;

    public void SetState(GarageState state)
    {
        if (currentState == state) return;

        currentState = state;
        OnGarageStateChanged?.Invoke(currentState);
    }

    public void SetDefaultState()
    {
        SetState(GarageState.None);
    }
}
