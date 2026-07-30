using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class MatchManager : MonoBehaviour
{
    public static MatchManager Instance { get; private set; }

    public MatchPhase CurrentMatchPhase { get; private set; }

    public event System.Action<MatchPhase> OnPhaseChanged;

    private List<CarDriver> drivers = new();
    public IReadOnlyList<CarDriver> Drivers => drivers;

    [SerializeField] private IntroCamera introCam;
    [SerializeField] private CountdownUI countdownUI;
    [SerializeField] private CarRespawnManager respawn;

    public enum MatchPhase
    {
        Intro,
        Countdown,
        Race,
        Finished
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        StartCoroutine(RunMatchFlow());
    }

    private IEnumerator RunMatchFlow()
    {
        // form drivers
        DriverSetup();

        yield return null;
        
        // intro camera
        yield return IntroRoutine();
        
        // countdown
        yield return CountdownRoutine();
        
        // race
        SetPhase(MatchPhase.Race);
        RaceProgressManager.Instance.BeginRace(drivers);
        
        // wait
        yield return new WaitUntil(() => RaceProgressManager.Instance.IsRaceFinished);

        // finish
        EndRace();
    }

    private IEnumerator IntroRoutine()
    {
        SetPhase(MatchPhase.Intro);

        if (introCam == null)
            yield break;
        
        yield return new WaitUntil(() => introCam.IsIntroCamFinished);
    }

    private IEnumerator CountdownRoutine()
    {
        SetPhase(MatchPhase.Countdown);

        if (countdownUI == null)
            yield break;

        yield return new WaitUntil(() => countdownUI.IsCountdownFinished);
    }

    private void DriverSetup()
    {
        int driverCount = MatchSettings.BotCount + 1;

        for (int i = 0; i < driverCount; i++)
        {
            drivers.Add(new CarDriver());

            drivers[i].Id = i;
            drivers[i].IsPlayer = i == 0;
            drivers[i].Car = null;
        }

        respawn.InitialiseRespawning(drivers);
    }

    private void SetPhase(MatchPhase phase)
    {
        CurrentMatchPhase = phase;
        OnPhaseChanged?.Invoke(CurrentMatchPhase);
    }

    private void EndRace()
    {
        SetPhase(MatchPhase.Finished);
    }
}
