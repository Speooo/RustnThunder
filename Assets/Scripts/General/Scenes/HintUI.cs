using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HintUI : MonoBehaviour
{
    [SerializeField] private GameObject hintWindow;
    [SerializeField] private TMP_Text hintLabel;
    [SerializeField] private Image image;

    private const float slowTimeDuration = 4f;

    public void ShowHint(string label, InputActionReference[] actions, Sprite hintImage = null)
    {
        StartCoroutine(StartHintProcess(label, actions, hintImage));
    }

    private IEnumerator StartHintProcess(string label, InputActionReference[] actions, Sprite hintImage)
    {
        hintWindow.SetActive(true);

        hintLabel.text = label;

        if (hintImage != null)
        {
            image.sprite = hintImage;
            image.color = new Color(image.color.r, image.color.g, image.color.b, 1f);
        }
        else
            image.color = new Color(image.color.r, image.color.g, image.color.b, 0f);

        Time.timeScale = 0.05f;

        yield return new WaitForSecondsRealtime(0.5f);

        float t = 0f;

        while (!RequiredActionsPressed(actions) && t < slowTimeDuration)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }

        Time.timeScale = 1f;
        hintWindow.SetActive(false);
    }

    private bool RequiredActionsPressed(InputActionReference[] actions)
    {
        foreach (InputActionReference action in actions)
        {
            if (!action.action.IsPressed())
                return false;
        }

        return true;
    }
}
