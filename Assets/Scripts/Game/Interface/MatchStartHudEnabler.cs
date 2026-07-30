using UnityEngine;

public class MatchStartHudEnabler : MonoBehaviour
{
    private void Awake()
    {
        MatchManager.Instance.OnPhaseChanged += OnPhaseChange;
        gameObject.SetActive(false);
    }

    private void OnPhaseChange(MatchManager.MatchPhase obj)
    {
        if (obj == MatchManager.MatchPhase.Countdown)
        {
            gameObject.SetActive(true);
        }
    }
}
