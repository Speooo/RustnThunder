using UnityEngine;

public class PauseMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject buttonMenu;
    [SerializeField] private GameObject optionsMenu;

    private bool isPaused;

    private void OnEnable()
    {
        if (PlayerInputManager.Instance == null)
            return;

        PlayerInputManager.Instance.EscapePressed += OnEscapePressed;
    }

    private void OnDisable()
    {
        PlayerInputManager.Instance.EscapePressed -= OnEscapePressed;
    }

    private void OnEscapePressed()
    {
        if (RaceProgressManager.Instance != null && RaceProgressManager.Instance.IsRaceFinished) return;

        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            isPaused = true;
            pauseMenu.SetActive(true);
            optionsMenu.SetActive(false);
            TimeFreeze();
        }
    }

    public void ResumeGame()
    {
        isPaused = false;
        pauseMenu.SetActive(false);
        TimeNormal();
    }

    public void ToOptions()
    {
        buttonMenu.SetActive(false);
        optionsMenu.SetActive(true);
    }

    public void BackFromOptions()
    {
        SaveSystem.Save();
        buttonMenu.SetActive(true);
        optionsMenu.SetActive(false);
    }

    public void BackToMenu()
    {
        TimeNormal();

        GameFlowManager.Instance.ReturnToMenu();
    }

    private void TimeNormal()
    {
        Time.timeScale = 1f;

        PlayerInputManager.Instance.DisableUI();
    }

    private void TimeFreeze()
    {
        Time.timeScale = 0f;

        PlayerInputManager.Instance.EnableUI();
    }
}
