using UnityEngine;
using DG.Tweening;

public class SettingsPanel : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform window;
    [SerializeField] private float openDuration = 0.35f;
    [SerializeField] private float closeDuration = 0.18f;

    private Sequence sequence;

    private void Awake()
    {
        SetClosedState();
    }

    public void Open()
    {
        KillSequence();

        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = true;
        canvasGroup.alpha = 0f;
        window.localScale = Vector3.one * 0.6f;

        // Pop in: fade in while the window scales up with a little overshoot
        sequence = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
        sequence.Append(canvasGroup.DOFade(1f, openDuration));
        sequence.Join(window.DOScale(Vector3.one, openDuration).SetEase(Ease.OutBack));
    }

    public void Close()
    {
        KillSequence();

        canvasGroup.interactable = false;

        // Faster on close than on open
        sequence = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
        sequence.Append(canvasGroup.DOFade(0f, closeDuration));
        sequence.Join(window.DOScale(Vector3.one * 0.8f, closeDuration).SetEase(Ease.InQuad));
        sequence.OnComplete(SetClosedState);
    }

    private void SetClosedState()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        window.localScale = Vector3.one * 0.6f;
    }

    private void KillSequence()
    {
        if (sequence != null)
        {
            sequence.Kill();
            sequence = null;
        }
    }
}