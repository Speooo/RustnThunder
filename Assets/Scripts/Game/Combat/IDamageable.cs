using UnityEngine;

public interface IDamageable
{
    Object DamageOwner { get; }

    void ApplyDamage(int amount);
    void ApplySpinLight();
    void ApplySpinHeavy();
}
