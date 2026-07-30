using Unity.Cinemachine;
using UnityEngine;

public class MenuCameraViewController : MonoBehaviour
{
    [SerializeField] private MainMenuManager menu;

    [SerializeField] private CinemachineCamera cineCam;
    [SerializeField] private CinemachineOrbitalFollow orbFollow;
    [SerializeField] private CinemachineInputAxisController inputAxisController;
    [SerializeField] private UnityEngine.InputSystem.InputActionReference fire2;

    [SerializeField] private Transform[] followPoints;

    private bool isInGarage;

    private void Awake()
    {
        menu.OnStateChanged += OnStateChanged;

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }

    private void OnEnable()
    {
        fire2.action.Enable();
    }

    private void OnDisable()
    {
        fire2.action.Disable();
    }

    public void OnStateChanged(MainMenuManager.MenuState newState)
    {
        isInGarage = false;
        inputAxisController.enabled = true;

        if (newState == MainMenuManager.MenuState.Garage)
        {
            orbFollow.Radius = 5f;
            orbFollow.HorizontalAxis.Range = new Vector2(-180f, 180f);
            orbFollow.HorizontalAxis.Wrap = true;
            orbFollow.VerticalAxis.Range = new Vector2(-8f, 40f);

            isInGarage = true;
        }
        else if (newState == MainMenuManager.MenuState.Options)
        {
            orbFollow.Radius = 4f;
            orbFollow.HorizontalAxis.Range = new Vector2(-5f, 5f);
            orbFollow.HorizontalAxis.Wrap = false;
            orbFollow.VerticalAxis.Range = new Vector2(-5f, 5f);
        }
        else
        {
            orbFollow.Radius = 7.5f;
            orbFollow.HorizontalAxis.Range = new Vector2(-10f, 10f);
            orbFollow.HorizontalAxis.Wrap = false;
            orbFollow.VerticalAxis.Range = new Vector2(10f, 25f);
        }

        cineCam.Follow = followPoints[(int)newState];
    }

    private void Update()
    {
        if (!isInGarage) return;

        bool isPressed = fire2.action.IsPressed();

        inputAxisController.enabled = isPressed;
        Cursor.visible = !isPressed;
    }
}
