using UnityEngine;

public abstract class WeaponData : ScriptableObject
{
    [Header("General")]
    public string displayName;
    public WeaponSocket.WeaponType socket;
    public SoundDefinition shootSfx;

    [Header("Stats")]
    public bool autoTargeting;
    [Min(1f)] public int damagePerHit;
    [Min(0.05f)] public float fireRate;
    [Min(0)] public float spreadDegrees;
    [Range(0f, 50f)] public float maxWeaponRange;
    [Range(1, 20)] public int maxBullets;

    [Header("Ai Hints")]
    [Range(0, 10)] public int minRangeHint;
    [Range(10, 50)] public int maxRangeHint;
}
