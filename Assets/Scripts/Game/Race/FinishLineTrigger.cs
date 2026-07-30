using UnityEngine;

public class FinishLineTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.root.TryGetComponent<CarController>(out CarController controller))
        {
            RaceProgressManager.Instance.CarPassedFinishLine(controller.Driver);
        }
    }
}
