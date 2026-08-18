using Unity.Cinemachine;
using UnityEngine;

public class CameraMenuTransition : MonoBehaviour
{
    [SerializeField] private CinemachineCamera cam;
    [SerializeField] private Animator garageAnimator;

    public void SwitchCamera(bool toGarage)
    {
        if (toGarage)
            OpenGates();
        else 
            CloseGates();
    }

    private void OpenGates()
    {
        cam.Priority = -1;
        garageAnimator.Play("DoorsOpening");
    }

    private void CloseGates()
    {
        cam.Priority = 1;
        garageAnimator.Play("DoorsClosing");
    }
}
