using UnityEngine;

public class VfxEnabler : MonoBehaviour
{
    [SerializeField] private ParticleSystem[] particleSystems;

    private void OnEnable()
    {
        foreach (var ps in particleSystems)
        {
            ps.Play();
        }
    }
}
