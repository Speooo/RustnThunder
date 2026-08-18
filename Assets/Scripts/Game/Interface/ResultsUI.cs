using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResultsUI : MonoBehaviour
{
    [SerializeField] private List<DriverResultsUI> driverResults;
    [SerializeField] private GameObject results;
    [SerializeField] private Button toggleSpectate;

    private int nextPlaceToFill;

    private void Start()
    {
        RaceProgressManager.Instance.OnDriverFinished += OnDriverFinished;
    }

    private void OnDriverFinished(CarDriver driver)
    {
        driverResults[nextPlaceToFill].UpdateDriverResult(driver);
        nextPlaceToFill++;

        if (!RaceProgressManager.Instance.PlayerFinished)
            return;

        results.SetActive(true);
        toggleSpectate.gameObject.SetActive(true);

        PlayerInputManager.Instance.EnableUI();
    }

    public void ToggleSpectate()
    {
        results.SetActive(!results.activeInHierarchy);
    }

    public void EndResults()
    {
        GameFlowManager.Instance.ReturnToMenu();
    }
}
