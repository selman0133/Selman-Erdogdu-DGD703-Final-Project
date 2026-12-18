using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

// 3D buton hissi: basınca sadece üst yüz (Face) aşağı çöker ve biraz kararır,
// üstüne gelince (fare) biraz büyür. Taban yerinde kalır.
// Kök objeye (taban görseli + Button) eklenir.
public class ButtonPress : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField] private RectTransform face;
    [SerializeField] private float pressDepth = 14f;
    [SerializeField] private float pressTime = 0.07f;
    [SerializeField] private float releaseTime = 0.25f;
    [SerializeField] private float hoverScale = 1.05f;
    [SerializeField] private Color pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);

    private Image faceImage;
    private Vector2 restPosition;
    private Vector3 restScale;
    private bool pressed;

    private Tween moveTween;
    private Tween scaleTween;
    private Tween colorTween;

    private void Awake()
    {
        if (face == null) return;

        restPosition = face.anchoredPosition;
        restScale = face.localScale;
        faceImage = face.GetComponent<Image>();
    }

    private void OnDisable()
    {
        pressed = false;
        KillTweens();

        if (face != null)
        {
            face.anchoredPosition = restPosition;
            face.localScale = restScale;
        }

        if (faceImage != null) faceImage.color = Color.white;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (face == null) return;

        if (scaleTween != null) scaleTween.Kill();
        scaleTween = face.DOScale(restScale * hoverScale, 0.12f)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true)
            .SetLink(face.gameObject);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (face == null) return;

        pressed = true;

        if (moveTween != null) moveTween.Kill();
        moveTween = face.DOAnchorPos(restPosition + Vector2.down * pressDepth, pressTime)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true)
            .SetLink(face.gameObject);

        if (faceImage != null)
        {
            if (colorTween != null) colorTween.Kill();
            colorTween = faceImage.DOColor(pressedColor, pressTime)
                .SetUpdate(true)
                .SetLink(faceImage.gameObject);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Release();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Release();

        if (face == null) return;

        if (scaleTween != null) scaleTween.Kill();
        scaleTween = face.DOScale(restScale, 0.12f)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true)
            .SetLink(face.gameObject);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();

#if UNITY_ANDROID || UNITY_IOS
        if (GameSettings.VibrationOn) Handheld.Vibrate();
#endif
    }

    private void Release()
    {
        if (!pressed || face == null) return;

        pressed = false;

        if (moveTween != null) moveTween.Kill();
        moveTween = face.DOAnchorPos(restPosition, releaseTime)
            .SetEase(Ease.OutBack)
            .SetUpdate(true)
            .SetLink(face.gameObject);

        if (faceImage != null)
        {
            if (colorTween != null) colorTween.Kill();
            colorTween = faceImage.DOColor(Color.white, releaseTime)
                .SetUpdate(true)
                .SetLink(faceImage.gameObject);
        }
    }

    private void KillTweens()
    {
        if (moveTween != null) moveTween.Kill();
        if (scaleTween != null) scaleTween.Kill();
        if (colorTween != null) colorTween.Kill();
    }
}
