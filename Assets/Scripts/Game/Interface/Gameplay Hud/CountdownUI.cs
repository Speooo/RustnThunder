using System.Collections;
using TMPro;
using UnityEngine;

public class CountdownUI : MonoBehaviour
{
    public bool IsCountdownFinished { get; private set; }

    [SerializeField] private TextMeshProUGUI cdText;

    private void Start()
    {
        MatchManager.Instance.OnPhaseChanged += OnPhaseChanged;
    }

    private void OnPhaseChanged(MatchManager.MatchPhase phase)
    {
        if (phase != MatchManager.MatchPhase.Countdown)
            return;

        StartCoroutine(StartCountdownRoutine());
    }

    private IEnumerator StartCountdownRoutine()
    {
        float t = 3f;
        cdText.gameObject.SetActive(true);

        while (t > 0)
        {
            t -= Time.deltaTime;

            if (t > 2)
            {
                cdText.text = 3f.ToString();
                yield return null;
            }
            else if (t > 1)
            {
                cdText.text = 2f.ToString();
                yield return null;
            }
            else
            {
                cdText.text = 1f.ToString();
                yield return null;
            }
        }

        cdText.text = "Go!";
        IsCountdownFinished = true;

        yield return new WaitForSeconds(2f);

        cdText.gameObject.SetActive(false);
    }
}
