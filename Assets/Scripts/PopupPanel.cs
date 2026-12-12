using UnityEngine;
using DG.Tweening;

// Pause, Win ve Lose panelleri için: büyüyerek açılır, küçülerek kapanır.
public class PopupPanel : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform window;
    [SerializeField] private float openDuration = 0.35f;
    [SerializeField] private float closeDuration = 0.28f;
    [SerializeField] private float closedScale = 0.5f;

    private Tween fadeTween;
    private Tween scaleTween;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        SetClosedState();
    }

    public void Open()
    {
        KillTweens();
        IsOpen = true;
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
        IsOpen = false;
        canvasGroup.interactable = false;

        fadeTween = canvasGroup.DOFade(0f, closeDuration).SetEase(Ease.InQuad).SetUpdate(true).SetLink(gameObject);
        scaleTween = window.DOScale(closedScale, closeDuration).SetEase(Ease.InBack).SetUpdate(true).SetLink(gameObject)
            .OnComplete(SetClosedState);
    }

    private void SetClosedState()
    {
        IsOpen = false;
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