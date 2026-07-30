using UnityEngine;

public class SpeedBoostPad : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.root.TryGetComponent<CarController>(out var cont))
            cont.StartBoost();
    }
}
