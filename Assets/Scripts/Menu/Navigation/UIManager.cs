using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    private readonly Stack<MenuScreen> screenStack = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(this.gameObject);

        Instance = this;

        PlayerInputManager.Instance.OnUINavigated += NavigatePressed;
        PlayerInputManager.Instance.OnUIBackPressed += Back;
    }

    private void OnDestroy()
    {
        PlayerInputManager.Instance.OnUINavigated -= NavigatePressed;
        PlayerInputManager.Instance.OnUIBackPressed -= Back;
    }

    public void ShowNewScreen(MenuScreen newScreen)
    {
        if (screenStack.Count > 0)
            screenStack.Peek().Hide();

        screenStack.Push(newScreen);
        newScreen.Show();
    }

    public void Back()
    {
        if (screenStack.Count <= 1)
            return;

        screenStack.Pop().Hide();
        screenStack.Peek().Show();
    }

    public bool ContainsScreen(MenuScreen screen)
    {
        return screenStack.Contains(screen);
    }

    private void NavigatePressed()
    {
        if (screenStack.TryPeek(out var screen) && EventSystem.current.currentSelectedGameObject == null)
        {
            EventSystem.current.SetSelectedGameObject(screen.FirstSelectedObject.gameObject);
        }
    }
}
