using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ConfirmationPopup : MenuScreen
{
    [SerializeField] private GameObject root;
    [SerializeField] private TMP_Text messageText;

    [Header("Buttons")]
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;

    public static ConfirmationPopup Instance { get; private set; }

    private Action onConfirm;
    private Action onCancel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;

        root.SetActive(false);

        confirmButton.onClick.AddListener(Confirm);
        cancelButton.onClick.AddListener(Cancel);
    }

    public void ShowPopup(string message, Action confirmAction, Action cancelAction = null)
    {
        root.SetActive(true);
        UIManager.Instance.ShowNewScreen(this);

        messageText.text = message;

        onConfirm = confirmAction;
        onCancel = cancelAction;

        EventSystem.current.SetSelectedGameObject(firstSelectedObject.gameObject);
    }

    private void Confirm()
    {
        onConfirm?.Invoke();

        OnClosedPopup();
    }

    private void Cancel()
    {
        onCancel?.Invoke();

        OnClosedPopup();
    }

    private void OnClosedPopup()
    {
        root.SetActive(false);

        onConfirm = null;
        onCancel = null;

        UIManager.Instance.Back();
    }
}
