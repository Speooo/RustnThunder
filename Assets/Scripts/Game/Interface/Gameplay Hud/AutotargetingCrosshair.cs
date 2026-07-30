using UnityEngine;
using DG.Tweening;

[DefaultExecutionOrder(-50)]
public class AutotargetingCrosshair : MonoBehaviour
{
    public static AutotargetingCrosshair Instance { get; private set; }

    [SerializeField] private RectTransform crosshair;
    [SerializeField] private CanvasGroup canvasGroup;

    private Transform target;

    private Tween pulseTween;
    private Tween rotateTween;

    private void Awake()
    {
        Instance = this;

        pulseTween = crosshair.DOScale(1.1f, 0.5f).SetLoops(-1, LoopType.Yoyo).SetAutoKill(false).Pause();
        rotateTween = crosshair.DORotate(new Vector3(0, 0, 360), 4f, RotateMode.FastBeyond360).SetEase(Ease.Linear).SetLoops(-1).SetAutoKill(false).Pause();
        canvasGroup.alpha = 0f;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        crosshair.position = Camera.main.WorldToScreenPoint(target.position);
    }

    public void Initialise(Weapon weapon)
    {
        weapon.OnTargetAcquired += AcquiredTarget;
        weapon.OnTargetLost += LostTarget;
    }

    private void AcquiredTarget(Transform t)
    {
        target = t;

        canvasGroup.DOKill();
        canvasGroup.DOFade(1f, 0.2f);
        pulseTween.Restart();
        rotateTween.Restart();
    }

    private void LostTarget()
    {
        target = null;

        canvasGroup.DOKill();
        canvasGroup.DOFade(0f, 0.2f);
        pulseTween.Pause();
        rotateTween.Pause();
    }
}
