using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private PlayerInputManager playerInputManager;
    [SerializeField] private GameFlowManager gameFlowManager;
    [SerializeField] private LoadingManager loadingManager;

    private void Awake()
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        // core
        SaveSystem.Initialise();
        UnlocksManager.Initialise();

        // game managers
        audioManager.Initialise();
        playerInputManager.Initialise();
        gameFlowManager.Initialise();
        loadingManager.Initialise();

        // finalise
        stopwatch.Stop();
        Debug.Log($"Save loaded in {stopwatch.ElapsedMilliseconds} ms.");

        GameFlowManager.Instance.OnBootstrapFinished();
    }
}
