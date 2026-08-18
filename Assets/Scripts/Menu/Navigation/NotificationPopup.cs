using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class NotificationPopup : MenuScreen
{
    [SerializeField] private TMP_Text messageText;

    [Header("Button")]
    [SerializeField] private Button confirmButton;

    public static NotificationPopup Instance { get; private set; }

    private Action confirmAction;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;

        confirmButton.onClick.AddListener(Confirm);

        gameObject.SetActive(false);
    }

    public void ShowPopup(string message, Action confirm)
    {
        UIManager.Instance.ShowNewScreen(this);
        Debug.Log("show popup ran");
        messageText.text = message;
        confirmAction = confirm;

        EventSystem.current.SetSelectedGameObject(confirmButton.gameObject);
    }

    private void Confirm()
    {
        confirmAction?.Invoke();

        confirmAction = null;

        UIManager.Instance.Back();

        gameObject.SetActive(false);
    }
}
