using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;

public class ConfirmationPopup : MonoBehaviour
{
    [SerializeField] private GameObject root;
    [SerializeField] private TMP_Text messageText;

    [Header("Buttons")]
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;

    private Action onConfirm;
    private Action onCancel;

    private void Awake()
    {
        root.SetActive(false);

        confirmButton.onClick.AddListener(Confirm);
        cancelButton.onClick.AddListener(Cancel);
    }

    public void Show(string message, Action confirmAction, Action cancelAction = null)
    {
        root.SetActive(true);

        messageText.text = message;

        onConfirm = confirmAction;
        onCancel = cancelAction;
    }

    private void Confirm()
    {
        root.SetActive(false);

        onConfirm?.Invoke();
    }

    private void Cancel()
    {
        root.SetActive(false);

        onCancel?.Invoke();
    }
}
