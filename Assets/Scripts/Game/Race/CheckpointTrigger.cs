using UnityEngine;

public class CheckpointTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.root.TryGetComponent<CarController>(out CarController controller))
        {
            RaceProgressManager.Instance.CarPassedCheckpoint(controller.Driver);
        }
    }
}
