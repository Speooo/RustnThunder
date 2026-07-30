using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;

public class NotificationPopup : MonoBehaviour
{
    [SerializeField] private GameObject root;
    [SerializeField] private TMP_Text messageText;

    [Header("Button")]
    [SerializeField] private Button confirmButton;

    private Action confirmAction;

    private void Awake()
    {
        root.SetActive(false);

        confirmButton.onClick.AddListener(Confirm);
    }

    public void Show(string message, Action confirm)
    {
        root.SetActive(true);

        messageText.text = message;
        confirmAction = confirm;
    }

    private void Confirm()
    {
        root.SetActive(false);

        confirmAction?.Invoke();

        confirmAction = null;
    }
}
