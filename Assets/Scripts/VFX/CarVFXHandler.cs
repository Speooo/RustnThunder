using UnityEngine;

public class CarVFXHandler : MonoBehaviour
{
    [SerializeField] private VFXType type;
    [SerializeField] private ParticleSystem ps;

    public VFXType Type => type;

    public enum VFXType
    {
        Smoke,
        Fire,
    }

    private void OnEnable()
    {
        ps.Clear();
        ps.Stop();
    }

    public void EnableVFX()
    {
        ps.Play();
    }

    public void DisableVFX()
    {
        ps.Clear();
        ps.Stop();
    }
}
