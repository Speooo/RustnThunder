using UnityEngine;

public class WeaponSocket : MonoBehaviour
{
    [SerializeField] private WeaponType type;

    public WeaponType Type => type;

    public enum WeaponType
    {
        Top,
        Flatbed,
        Door,
        Bonnet,
    }
}
