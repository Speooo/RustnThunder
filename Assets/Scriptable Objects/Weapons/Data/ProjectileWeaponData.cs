using UnityEngine;

[CreateAssetMenu(fileName = "new Projectile Weapon", menuName = "Scriptable Objects/Weapons/Projectile Weapon")]
public class ProjectileWeaponData : WeaponData
{
    [Header("Projectile Weapon")]
    public GameObject projectilePrefab;
    [Min(0)] public float speed;
    [Min(0)] public float mass;
    [Min(0)] public float upwardDegreesOffset;
}
