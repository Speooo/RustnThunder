using UnityEngine;

public class IntroFinalTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        GameFlowManager.Instance.FinishTutorial();
    }
}
