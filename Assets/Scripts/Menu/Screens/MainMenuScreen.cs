using UnityEngine;

public class MainMenuScreen : MenuScreen
{
    [Header("Screens")]
    [SerializeField] private MenuScreen playScreen;
    [SerializeField] private MenuScreen garageScreen;
    [SerializeField] private MenuScreen optionsScreen;

    private void Start()
    {
        UIManager.Instance.ShowNewScreen(this);
    }

    public void PlayButton()
    {
        UIManager.Instance.ShowNewScreen(playScreen);
    }

    public void GarageButton()
    {
        UIManager.Instance.ShowNewScreen(garageScreen);
    }

    public void OptionsButton()
    {
        UIManager.Instance.ShowNewScreen(optionsScreen);
    }

    public void ExitGameButton()
    {
        ConfirmationPopup.Instance.ShowPopup("Are you sure you want to quit?", GameFlowManager.Instance.QuitGame);
    }
}
