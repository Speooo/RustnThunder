using UnityEngine;

public class CarHitbox : MonoBehaviour, IDamageable
{
    private CarHealth car;
    private Rigidbody rb;
    public CarHealth Car => car;
    public Object DamageOwner => car;

    private void Awake()
    {
        car = transform.root.GetComponent<CarHealth>();
        rb = transform.root.GetComponent<Rigidbody>();

        if (car == null && transform.root.TryGetComponent<CarController>(out _))
            Debug.LogError("Car hitbox couldn't find carhealth in root.");
    }

    public void ApplyDamage(int amount)
    {
        car.ReceiveDamage(amount);
    }

    public void ApplySpinLight()
    {
        float torque = 2000f;

        rb.AddTorque(Random.onUnitSphere * torque, ForceMode.Impulse);
    }

    public void ApplySpinHeavy()
    {
        float force = 5000f;
        float torque = 3500f;

        rb.AddForce(Vector3.up * force, ForceMode.Impulse);
        rb.AddTorque(Random.onUnitSphere * torque, ForceMode.Impulse);
    }
}
