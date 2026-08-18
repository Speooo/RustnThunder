using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputManager : MonoBehaviour
{
    public static PlayerInputManager Instance { get; private set; }

    public InputActions InputActions { get; private set; }

    public event Action EscapePressed;
    public event Action OnUIBackPressed;
    public event Action OnUINavigated;

    public void Initialise()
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

        InputActions = new();
        InputActions.General.Enable();
        
        EnableUI();

        InputActions.General.Pause.performed += OnEscapePress;
    }

    private void OnEscapePress(InputAction.CallbackContext context)
    {
        EscapePressed?.Invoke();
    }

    private void OnUINavigate(InputAction.CallbackContext context)
    {
        OnUINavigated?.Invoke();
    }

    private void OnUIBackPress(InputAction.CallbackContext context)
    {
        OnUIBackPressed?.Invoke();
    }

    public void EnableUI()
    {
        InputActions.UI.Enable();
        InputActions.Car.Disable();

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        InputActions.UI.Navigate.performed += OnUINavigate;
        InputActions.UI.Back.performed += OnUIBackPress;
    }

    public void DisableUI()
    {
        InputActions.UI.Disable();
        InputActions.Car.Enable();

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        InputActions.UI.Navigate.performed -= OnUINavigate;
        InputActions.UI.Back.performed -= OnUIBackPress;
    }
}
