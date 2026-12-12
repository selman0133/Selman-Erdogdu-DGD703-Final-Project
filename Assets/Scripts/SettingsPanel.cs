using UnityEngine;
using DG.Tweening;

public class SettingsPanel : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform window;
    [SerializeField] private float openDuration = 0.35f;
    [SerializeField] private float closeDuration = 0.28f;
    [SerializeField] private float closedScale = 0.5f;

    private Tween fadeTween;
    private Tween scaleTween;

    private void Awake()
    {
        SetClosedState();
    }

    public void Open()
    {
        KillTweens();
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        window.localScale = Vector3.one * 0.6f;
        canvasGroup.alpha = 0f;

        fadeTween = canvasGroup.DOFade(1f, openDuration).SetUpdate(true).SetLink(gameObject);
        scaleTween = window.DOScale(1f, openDuration).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
    }

    public void Close()
    {
        KillTweens();
        canvasGroup.interactable = false;

        // Fade, pencere küçüldükten sonra tamamen bitsin diye biraz daha yavaş
        fadeTween = canvasGroup.DOFade(0f, closeDuration).SetEase(Ease.InQuad).SetUpdate(true).SetLink(gameObject);
        scaleTween = window.DOScale(closedScale, closeDuration).SetEase(Ease.InBack).SetUpdate(true).SetLink(gameObject)
            .OnComplete(SetClosedState);
    }

    private void SetClosedState()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        window.localScale = Vector3.one;
    }

    private void KillTweens()
    {
        if (fadeTween != null) fadeTween.Kill();
        if (scaleTween != null) scaleTween.Kill();
    }
}