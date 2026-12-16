using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

// 3D buton hissi: basınca sadece üst yüz (Face) aşağı çöker, taban yerinde kalır.
// Kök objeye (taban görseli + Button) eklenir.
public class ButtonPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField] private RectTransform face;
    [SerializeField] private float pressDepth = 14f;
    [SerializeField] private float pressTime = 0.07f;
    [SerializeField] private float releaseTime = 0.25f;

    private Vector2 restPosition;
    private bool pressed;

    private void Awake()
    {
        if (face != null) restPosition = face.anchoredPosition;
    }

    private void OnDisable()
    {
        pressed = false;
        if (face != null)
        {
            face.DOKill();
            face.anchoredPosition = restPosition;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (face == null) return;

        pressed = true;
        face.DOKill();
        face.DOAnchorPos(restPosition + Vector2.down * pressDepth, pressTime)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true)
            .SetLink(face.gameObject);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Release();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Release();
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
        face.DOKill();
        face.DOAnchorPos(restPosition, releaseTime)
            .SetEase(Ease.OutBack)
            .SetUpdate(true)
            .SetLink(face.gameObject);
    }
}