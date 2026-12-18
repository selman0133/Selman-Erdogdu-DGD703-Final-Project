using UnityEngine;
using DG.Tweening;

// Level Completed açılınca yıldızlar sırayla dönerek ve büyüyerek yerine gelir.
public class StarPop : MonoBehaviour
{
    private PopupPanel panel;
    private RectTransform[] stars;
    private Vector3[] restRotations;
    private bool wasOpen;

    public void Setup(PopupPanel popup, RectTransform[] starObjects)
    {
        panel = popup;
        stars = starObjects;
        restRotations = new Vector3[stars.Length];
        for (int i = 0; i < stars.Length; i++) restRotations[i] = stars[i].localEulerAngles;
    }

    private void Update()
    {
        if (panel == null || stars == null) return;

        bool open = panel.IsOpen;
        if (open && !wasOpen) Play();
        wasOpen = open;
    }

    private void Play()
    {
        for (int i = 0; i < stars.Length; i++)
        {
            RectTransform star = stars[i];
            star.DOKill();
            star.localScale = Vector3.zero;
            star.localEulerAngles = restRotations[i] + new Vector3(0f, 0f, 200f);

            float delay = 0.3f + i * 0.2f;

            star.DOScale(1f, 0.35f).SetDelay(delay).SetEase(Ease.OutBack, 3f).SetUpdate(true).SetLink(star.gameObject);
            star.DOLocalRotate(restRotations[i], 0.35f).SetDelay(delay).SetEase(Ease.OutCubic).SetUpdate(true).SetLink(star.gameObject);
        }
    }
}

