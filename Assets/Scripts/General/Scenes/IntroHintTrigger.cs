using UnityEngine;
using UnityEngine.InputSystem;

public class IntroHintTrigger : MonoBehaviour
{
    [SerializeField] private IntroCoordinator coordinator;
    [SerializeField] private HintUI hint;
    [SerializeField] private string hintLabel;
    [SerializeField] private Sprite hintImage;
    [SerializeField] private InputActionReference[] hintInputs;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;
        if (!other.CompareTag("Player")) return;

        if (hint != null)
            hint.ShowHint(hintLabel, hintInputs, hintImage);

        coordinator.EnterNextHintStage();
        hasTriggered = true;
    }
}
