using UnityEngine;

public class GarageCustomisationUIManager : MonoBehaviour
{
    public enum GarageCustomisationState
    {
        None,
        Body,
        Bonnet,
        Wheels,
        Motor,
        Exhaust,
        Fender_Front,
        Fender_Rear,
        Bumper_Front,
        Bumper_Rear,
    }

    public event System.Action<GarageCustomisationState> OnGarageCustomisationStateChanged;

    private GarageCustomisationState currentState = GarageCustomisationState.None;

    public void SetState(GarageCustomisationState state)
    {
        if (currentState == state)
            return;

        currentState = state;
        OnGarageCustomisationStateChanged?.Invoke(currentState);
    }
    // used by back button in garage
    public void SetDefaultState()
    {
        SetState(GarageCustomisationState.None);
    }
}
