using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class LivePositionsUI : MonoBehaviour
{
    [SerializeField] private MatchManager manager;

    [SerializeField] private TMP_Text[] positionTexts;

    private float updateTimer;
    private float updateInterval = 1f;

    List<CarDriver> leaderboard;

    private void Start()
    {
        leaderboard = manager.Drivers.OrderByDescending(d => d.CurrentLap).ThenByDescending(d => d.ClosestGuideIndex).ToList();
    }

    private void Update()
    {
        updateTimer -= Time.deltaTime;

        if (updateTimer < 0)
        {
            updateTimer = updateInterval;

            UpdatePositions();
        }
    }

    private void UpdatePositions()
    {
        var activeDrivers = manager.Drivers.Where(d => !d.HasFinished).OrderByDescending(d => d.RaceProgress).ToList();

        int activeIndex = 0;

        for (int i = 0; i < leaderboard.Count; i++)
        {
            if (leaderboard[i].HasFinished) continue;

            leaderboard[i] = activeDrivers[activeIndex++];
        }

        for (int i = 0; i < leaderboard.Count; i++)
        {
            string driverName = leaderboard[i].IsPlayer ? "You" : "Bot " + leaderboard[i].Id;
            positionTexts[i].text = (i + 1) + ". " + driverName;
        }

        //var sortedDrivers = manager.Drivers.OrderByDescending(d => d.LapsCompleted).ThenByDescending(d => d.ClosestGuideIndex).ToList();

        //for (int i = 0; i < positionTexts.Length; i++)
        //{
        //    if (sortedDrivers[i] == null)
        //    {
        //        positionTexts[i].text = "";
        //        return;
        //    }

        //    string driverName = sortedDrivers[i].IsPlayer ? "You" : "Bot " + sortedDrivers[i].Id;
        //    positionTexts[i].text = (i + 1) + ". " + driverName;
        //}
    }
}
