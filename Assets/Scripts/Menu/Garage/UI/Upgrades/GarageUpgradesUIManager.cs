using UnityEngine;

public class GarageUpgradesUIManager : MonoBehaviour
{
    public enum GarageUpgradesState
    {
        None,
        Engine,
        TopSpeed,
        Brakes,
        Steering,
        TireGrip,
    }

    public event System.Action<GarageUpgradesState> OnGarageUpgradesStateChanged;

    private GarageUpgradesState currentState = GarageUpgradesState.None;

    public void SetState(GarageUpgradesState state)
    {
        if (currentState == state)
            return;

        currentState = state;
        OnGarageUpgradesStateChanged?.Invoke(currentState);
    }
    // used by back button in garage
    public void SetDefaultState()
    {
        SetState(GarageUpgradesState.None);
    }
}
