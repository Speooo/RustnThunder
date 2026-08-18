using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private GameObject canvasUI;
    [SerializeField] private Image loadingBarFill;

    public static LoadingManager Instance { get; private set; }

    private float minimumLoadingTime = 0.5f;
    private float fadeDuration = 1f;

    private bool isLoading = false;

    public void Initialise()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        canvasGroup.alpha = 0f;
        canvasUI.SetActive(false);
    }

    public void LoadScene(string sceneName)
    {
        if (isLoading)
            return;

        StartCoroutine(LoadRoutine(sceneName));
    }

    private IEnumerator FadeIn()
    {
        float t = 0f;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;

            canvasGroup.alpha = Mathf.Clamp01(t / fadeDuration);

            yield return null;
        }

        canvasGroup.alpha = 1f;
    }

    private IEnumerator FadeOut()
    {
        float t = fadeDuration;

        while (t > 0)
        {
            t -= Time.deltaTime;

            canvasGroup.alpha = Mathf.Clamp01(t / fadeDuration);

            yield return null;
        }

        canvasGroup.alpha = 0f;
    }

    private IEnumerator LoadRoutine(string sceneName)
    {
        isLoading = true;

        yield return FadeIn();

        canvasUI.SetActive(true);

        float t = 0f;

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        while (t < minimumLoadingTime && operation.progress < 0.9f)
        {
            t += Time.deltaTime;

            loadingBarFill.fillAmount = operation.progress / 0.9f;

            yield return null;
        }

        loadingBarFill.fillAmount = 1f;

        yield return new WaitForSeconds(0.5f);

        operation.allowSceneActivation = true;

        yield return operation;

        yield return null;

        yield return FadeOut();

        canvasUI.SetActive(false);

        isLoading = false;
    }
}
