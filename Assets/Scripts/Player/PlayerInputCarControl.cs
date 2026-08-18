using UnityEngine;

public class PlayerInputCarControl : MonoBehaviour, ICarInputSource
{
    public static PlayerInputCarControl Instance;

    private InputState current;

    private InputActions inputActions;

    private bool inputLocked = true;
    public bool IsInputLocked => inputLocked;
    public void SetInputLocked(bool locked) => inputLocked = locked;

    private void Awake()
    {
        Instance = this;
        
        if (PlayerInputManager.Instance != null)
        {
            inputActions = PlayerInputManager.Instance.InputActions;
        }
        else
        {
            inputActions = new();
            inputActions.Car.Enable();
        }
    }

    private void Update()
    {
        current = inputLocked ? default : GatherInput();
    }

    public InputState GetInput()
    {
        return current;
    }

    private InputState GatherInput()
    {
        return new InputState(
            Mathf.Clamp(inputActions.Car.Throttle.ReadValue<float>(), -1f, 1f),
            Mathf.Clamp(inputActions.Car.Steering.ReadValue<float>(), -1f, 1f),
            inputActions.Car.Handbreak.IsPressed(),
            inputActions.Car.Boost.WasPressedThisFrame(),
            inputActions.Car.PrimaryFire.IsPressed(),
            inputActions.Car.SecondaryFire.IsPressed());
    }
}

public readonly struct InputState
{
    public readonly float Throttle;
    public readonly float Steer;
    public readonly bool Handbrake;
    public readonly bool Boost;
    public readonly bool PrimaryFire;
    public readonly bool SecondaryFire;

    public InputState(float throttle, float steer, bool brake, bool boost, bool primaryFire, bool secondaryFire)
    {
        Throttle = throttle;
        Steer = steer;
        Handbrake = brake;
        Boost = boost;
        PrimaryFire = primaryFire;
        SecondaryFire = secondaryFire;
    }
}
