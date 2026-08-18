using UnityEngine;

public class BootstrapGameSettings : MonoBehaviour
{
    private void Awake()
    {
        Application.targetFrameRate = 120;
    }
}
