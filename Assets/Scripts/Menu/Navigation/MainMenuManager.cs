using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    public enum MenuState
    {
        Title,
        Main,
        CreateMatch,
        Garage,
        Options,
        ExitGame
    }

    public event System.Action<MenuState> OnStateChanged;

    private MenuState currentState = MenuState.Title;

    private void Start()
    {
        SetState(1);
    }

    public void SetState(int index)
    {
        if ((int)currentState == index)
            return;

        currentState = (MenuState)index;
        OnStateChanged?.Invoke(currentState);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
