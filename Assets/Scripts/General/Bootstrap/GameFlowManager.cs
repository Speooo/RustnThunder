using UnityEngine;

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance { get; private set; }

    public void Initialise()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void OnBootstrapFinished()
    {
        if (!SaveSystem.CurrentSave.completedTutorial)
            StartSetup();
        else
            StartSplash();
    }

    public void OnSetupFinished()
    {
        StartSplash();
    }

    public void OnSplashFinished()
    {
        if (!SaveSystem.CurrentSave.completedTutorial)
            StartTutorial();
        else
            ReturnToMenu();
    }

    private void StartSetup()
    {
        LoadingManager.Instance.LoadScene(Scenes.Setup);
        AudioManager.Instance.Music.PlayNextTrack();
    }

    private void StartSplash()
    {
        LoadingManager.Instance.LoadScene(Scenes.SplashScreen);
        AudioManager.Instance.Music.StopMusic();
    }

    public void StartTutorial()
    {
        PlayerInputManager.Instance.DisableUI();
        LoadingManager.Instance.LoadScene(Scenes.Intro);
        AudioManager.Instance.Music.StopMusic();
    }

    public void FinishTutorial()
    {
        SaveSystem.CurrentSave.completedTutorial = true;
        SaveSystem.Save();

        ReturnToMenu();
    }

    public void StartRace()
    {
        PlayerInputManager.Instance.DisableUI();
        LoadingManager.Instance.LoadScene(MatchSettings.MapName);
        AudioManager.Instance.Music.PlayNextTrack();
    }

    public void ReturnToMenu()
    {
        PlayerInputManager.Instance.EnableUI();
        LoadingManager.Instance.LoadScene(Scenes.MainMenu);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
