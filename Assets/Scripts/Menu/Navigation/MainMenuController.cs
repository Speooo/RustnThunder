using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject createMatchMenu;
    [SerializeField] private GameObject garageMenu;
    [SerializeField] private GameObject optionsMenu;
    [SerializeField] private GameObject exitGameButton;

    [SerializeField] private Selectable createMatchButton;

    private MainMenuManager manager;

    private void Awake()
    {
        manager = GetComponent<MainMenuManager>();

        manager.OnStateChanged += OnMenuChanged;
    }

    private void OnMenuChanged(MainMenuManager.MenuState newState)
    {
        mainMenu.SetActive(false);
        createMatchMenu.SetActive(false);
        garageMenu.SetActive(false);
        optionsMenu.SetActive(false);
        exitGameButton.SetActive(false);

        switch (newState)
        {
            case MainMenuManager.MenuState.Title:
                break;

            case MainMenuManager.MenuState.Main:
                mainMenu.SetActive(true);
                exitGameButton.SetActive(true);

                EventSystem.current.SetSelectedGameObject(createMatchButton.gameObject);
                break;

            case MainMenuManager.MenuState.CreateMatch:
                createMatchMenu.SetActive(true);
                break;

            case MainMenuManager.MenuState.Garage:
                garageMenu.SetActive(true);
                break;

            case MainMenuManager.MenuState.Options:
                optionsMenu.SetActive(true);
                break;
        }
    }
}
