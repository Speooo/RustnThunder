using TMPro;
using UnityEngine;

public class RaceProgressUI : MonoBehaviour
{
    [SerializeField] private RaceProgressManager raceProgress;
    [SerializeField] private TMP_Text textField;

    private CarDriver player;

    private float updateTimer;
    private float updateInterval = 1f;

    private int currentPercent;

    private bool isLaps;

    private System.Action uiDelegate;

    private void Start()
    {
        foreach (CarDriver driver in MatchManager.Instance.Drivers)
        {
            if (driver.IsPlayer)
                player = driver;
        }

        isLaps = raceProgress.TotalLaps > 1;

        if (isLaps)
        {
            uiDelegate = UpdateLaps;
        }
        else
        {
            uiDelegate = UpdateSprint;
        }
    }

    private void Update()
    {
        updateTimer -= Time.deltaTime;

        if (updateTimer < 0)
        {
            updateTimer = updateInterval;
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        if (uiDelegate == null) return;
        uiDelegate();
    }

    private void UpdateLaps()
    {
        textField.text = $"Lap: {player.CurrentLap}/{raceProgress.TotalLaps}";
    }

    private void UpdateSprint()
    {
        if (!player.HasFinished)
            currentPercent = Mathf.Max(currentPercent, (int)Mathf.Round(player.ClosestGuideIndex * 100f / raceProgress.TotalGuideIndexes));
        else
            currentPercent = 100;

        textField.text = $"{Mathf.Max(currentPercent)}%";
    }
}
