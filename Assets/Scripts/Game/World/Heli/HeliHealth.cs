using UnityEngine;

public class HeliHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth;

    public Object DamageOwner => this;

    private Rigidbody rb;

    private int currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void ApplyDamage(int amount)
    {
        currentHealth -= amount;
        Debug.Log("Heli took damage");
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Destroy(this.gameObject);
    }

    public void ApplySpinLight()
    {
        float torque = 750f;

        rb.AddTorque(Random.onUnitSphere * torque, ForceMode.Impulse);
    }

    public void ApplySpinHeavy()
    {
        float force = 7500f;
        float torque = 3500f;

        rb.AddForce(Vector3.up * force, ForceMode.Impulse);
        rb.AddTorque(Random.onUnitSphere * torque, ForceMode.Impulse);
    }
}
