using System.Collections.Generic;
using UnityEngine;

public class ResultsUI : MonoBehaviour
{
    [SerializeField] private List<DriverResultsUI> driverResults;

    [SerializeField] private GameObject results;

    private int nextPlaceToFill;

    private void Start()
    {
        MatchManager.Instance.OnPhaseChanged += OnPhaseChanged;
        RaceProgressManager.Instance.OnDriverFinished += OnDriverFinished;
    }

    private void OnPhaseChanged(MatchManager.MatchPhase phase)
    {
        if (phase != MatchManager.MatchPhase.Finished)
            return;

        results.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnDriverFinished(CarDriver driver)
    {
        driverResults[nextPlaceToFill].UpdateDriverResult(driver);
        nextPlaceToFill++;
    }
}
