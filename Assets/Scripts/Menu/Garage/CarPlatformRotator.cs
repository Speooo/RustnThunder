using UnityEngine;

public class CarPlatformRotator : MonoBehaviour
{
    [SerializeField] private Transform platform;

    private float rotationSpeed = 100f;
    private float rotation;

    private void Update()
    {
        rotation = PlayerInputManager.Instance.InputActions.UI.CarRotation.ReadValue<float>();

        platform.Rotate(platform.up, rotation * rotationSpeed * Time.deltaTime);
    }
}
