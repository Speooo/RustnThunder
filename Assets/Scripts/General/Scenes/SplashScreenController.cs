using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.Playables;

public class SplashScreenController : MonoBehaviour
{
    [SerializeField] private PlayableDirector director;
    [SerializeField] private CanvasGroup textCG;

    private Tween textTween;

    private void Awake()
    {
        textTween = textCG.DOFade(0.4f, 1f).SetLoops(-1, LoopType.Yoyo).SetAutoKill(false).Pause();
    }

    private void OnEnable()
    {
        director.stopped += OnTimelineFinished;
        
        textCG.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        director.stopped -= OnTimelineFinished;
    }

    private void OnTimelineFinished(PlayableDirector dir)
    {
        textCG.gameObject.SetActive(true);
        textTween.Restart();
        InputSystem.onAnyButtonPress.CallOnce(OnAnyButtonPress);

        AudioManager.Instance.Music.PlayMainMenuTheme();
    }

    private void OnAnyButtonPress(InputControl control)
    {
        textTween.Kill();
        StartCoroutine(OnBeginRoutine());
    }

    private IEnumerator OnBeginRoutine()
    {
        float t = 0.5f;

        while (t > 0f)
        {
            t -= Time.deltaTime;

            textCG.alpha = Mathf.Clamp01(t / 0.5f);

            yield return null;
        }

        yield return new WaitForSeconds(1f);

        GameFlowManager.Instance.OnSplashFinished();
    }
}
