using UnityEngine;

public class PlayerInputCarControl : MonoBehaviour, ICarInputSource
{
    public static PlayerInputCarControl Instance;

    private InputState current;

    private InputSystem inputSystem;

    private bool inputLocked = true;
    public bool IsInputLocked => inputLocked;
    public void SetInputLocked(bool locked) => inputLocked = locked;

    private void Awake()
    {
        Instance = this;
        
        if (PlayerInputManager.Instance != null)
        {
            inputSystem = PlayerInputManager.Instance.InputSystem;
        }
        else
        {
            inputSystem = new();
            inputSystem.Car.Enable();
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
            Mathf.Clamp(inputSystem.Car.Throttle.ReadValue<float>(), -1f, 1f),
            Mathf.Clamp(inputSystem.Car.Steering.ReadValue<float>(), -1f, 1f),
            inputSystem.Car.Handbreak.IsPressed(),
            inputSystem.Car.Boost.WasPressedThisFrame(),
            inputSystem.Car.PrimaryFire.IsPressed(),
            inputSystem.Car.SecondaryFire.IsPressed());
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
