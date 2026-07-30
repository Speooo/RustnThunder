using UnityEngine;

public class WeaponMuzzles : MonoBehaviour
{
    [SerializeField] private Transform[] muzzles;

    public Transform[] Muzzles => muzzles;
}
