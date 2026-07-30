using System.Collections.Generic;
using UnityEngine;

public class RaceProgressManager : MonoBehaviour
{
    public static RaceProgressManager Instance { get; private set; }

    public bool IsRaceFinished { get; private set; }

    [SerializeField] private SplineGuideAsset guide;
    [SerializeField] private int lapsToFinish = 1;

    public event System.Action<CarDriver> OnDriverFinished;

    public SplineGuideAsset Guide => guide;
    public int TotalLaps => lapsToFinish;
    public int TotalGuideIndexes => guide.points.Count;

    private List<CarDriver> drivers;

    private float closestIndexUpdateInterval = 0.2f;
    private float closestUpdateTimer;

    private bool raceStarted = false;
    private int nextFinishPlace = 0;

    private int carsFinished = 0;

    private float raceTimer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    private void Update()
    {
        if (!raceStarted)
            return;

        UpdateDriverTrackPositions();
        raceTimer += Time.deltaTime;
    }

    public void BeginRace(List<CarDriver> carDrivers)
    {
        drivers = carDrivers;
        IsRaceFinished = false;
        raceStarted = true;
        raceTimer = 0f;

        for (int i = 0;  i < drivers.Count; i++)
        {
            carDrivers[i].FinishedTime = 0f;
            carDrivers[i].Car.Input.SetInputLocked(false);
        }
    }

    private void UpdateDriverTrackPositions()
    {
        if (closestUpdateTimer < 0)
        {
            foreach (CarDriver driver in drivers)
            {
                if (!driver.IsAlive)
                    continue;

                driver.ClosestGuideIndex = FindClosestIndexWindowed(driver.Car.transform.position, driver.ClosestGuideIndex, 40); // 40 window to search
                driver.RaceProgress = driver.CurrentLap * TotalGuideIndexes + driver.ClosestGuideIndex;
            }

            closestUpdateTimer = closestIndexUpdateInterval;
        }
        else
            closestUpdateTimer -= Time.deltaTime;
    }

    public void CarPassedCheckpoint(CarDriver driver)
    {
        if (driver != null && !driver.CheckpointPassed)
        {
            driver.CheckpointPassed = true;
        }
    }

    public void CarPassedFinishLine(CarDriver driver)
    {
        if (driver == null)
            return;

        if (!driver.CheckpointPassed)
            return;
        
        driver.CheckpointPassed = false;
        driver.CurrentLap++;

        if (driver.CurrentLap > lapsToFinish && !driver.HasFinished)
        {
            driver.FinishedTime = raceTimer;
            driver.HasFinished = true;
            driver.FinishPlace = ++nextFinishPlace;

            driver.Car.GetComponent<OnFinishedCarStopper>().StopCarComponents();
            OnDriverFinished?.Invoke(driver);

            carsFinished++;

            if (carsFinished >= drivers.Count)
            {
                IsRaceFinished = true;
            }
        }
    }

    public int FindClosestIndexWindowed(Vector3 pos, int hint, int window)
    {
        int count = guide.points.Count;
        if (count == 0) return 0;

        hint = Mathf.Clamp(hint, 0, count - 1);

        int half = Mathf.Max(1, window / 2);
        float best = float.PositiveInfinity;
        int bestIdx = hint;

        for (int o = -half; o <= half; o++)
        {
            int i = hint + o;

            if (guide.isLoop)
            {
                i %= count;
                if (i < 0) i += count;
            }
            else
            {
                if (i < 0 || i >= count) continue;
            }

            float d = (guide.points[i] - pos).sqrMagnitude;
            if (d < best)
            {
                best = d;
                bestIdx = i;
            }
        }

        return bestIdx;
    }

    public bool TryFindClosestIndexInFront(Vector3 pos, int hint, int window, out int bestIndex)
    {
        bestIndex = 0;
        int count = guide.points.Count;
        if (count == 0) return false;

        hint = Mathf.Clamp(hint, 0, count - 1);

        int searchLength = Mathf.Min(window + 1, count);

        float bestDistSqr = float.PositiveInfinity;
        int bestIdx = hint;
        
        for (int i = 0; i < searchLength; i++)
        {
            int offset = hint + i;

            if (guide.isLoop)
            {
                offset %= count;
            }
            else if (offset >= count)
            {
                break;
            }

            float distSqr = (guide.points[offset] - pos).sqrMagnitude;
            if (distSqr < bestDistSqr)
            {
                bestDistSqr = distSqr;
                bestIdx = offset;
            }
        }
        bestIndex = bestIdx;
        
        if (bestIndex > hint)
        {
            return true;
        }

        return false;
    }

    public int FindClosestIndexRaw(Vector3 pos)
    {
        int count = guide.points.Count;
        if (count == 0)
        {
            Debug.LogError("Error. Guide had a count of 0.");
            return 0;
        }

        float bestDistSqr = float.PositiveInfinity;
        int bestIndex = 0;

        for (int i = 0; i < count; i++)
        {
            float d = (guide.points[i] - pos).sqrMagnitude;

            if (d < bestDistSqr)
            {
                bestDistSqr = d;
                bestIndex = i;
            }
        }

        return bestIndex;
    }

    [ContextMenu("Player Finished Race")]
    public void FinishRace()
    {
        CarDriver driver = null;

        foreach (CarDriver d in drivers)
        {
            if (!d.IsPlayer) continue;

            driver = d;
        }

        if (driver == null) return;

        driver.FinishedTime = raceTimer;
        driver.HasFinished = true;
        driver.FinishPlace = ++nextFinishPlace;

        driver.Car.GetComponent<OnFinishedCarStopper>().StopCarComponents();
        OnDriverFinished?.Invoke(driver);

        carsFinished++;

        if (carsFinished >= drivers.Count)
        {
            IsRaceFinished = true;
        }
    }
}
