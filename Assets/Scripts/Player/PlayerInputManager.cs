using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputManager : MonoBehaviour
{
    public static PlayerInputManager Instance { get; private set; }

    public InputSystem InputSystem { get; private set; }

    public event Action EscapePressed;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        InputSystem = new();
        InputSystem.General.Enable();
        InputSystem.Car.Enable();

        InputSystem.General.Pause.performed += OnEscapePressed;
    }

    private void OnEscapePressed(InputAction.CallbackContext context)
    {
        EscapePressed?.Invoke();
    }
}
