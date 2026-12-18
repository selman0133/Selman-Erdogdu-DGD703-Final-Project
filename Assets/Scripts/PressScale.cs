using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

// Butona basınca hafifçe küçülür, bırakınca yaylanarak geri döner (basma hissi).
// breathe açıksa buton beklerken yavaşça nefes alır.
public class PressScale : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private float pressedScale = 0.9f;
    [SerializeField] private bool breathe;
    [SerializeField] private float breatheAmount = 1.05f;

    private Vector3 baseScale;
    private bool pressed;
    private Button button;
    private bool initialised;
    private bool hovering;
    private Vector2 basePosition;
    private RectTransform rect;

    // Sadece üzerine gelince hafif nefes alır.
    public bool HoverBreathe;

    // Basınca hafifçe aşağı gömülür.
    public bool Sink;

    public bool Breathe
    {
        get { return breathe; }
        set
        {
            breathe = value;
            if (initialised && isActiveAndEnabled)
            {
                if (breathe) StartBreathe();
                else
                {
                    transform.DOKill();
                    transform.localScale = baseScale;
                }
            }
        }
    }

    private void Init()
    {
        if (initialised) return;
        initialised = true;
        baseScale = transform.localScale;
        button = GetComponent<Button>();
        rect = transform as RectTransform;
        if (rect != null) basePosition = rect.anchoredPosition;
    }

    private void Awake()
    {
        Init();
    }

    private void OnEnable()
    {
        Init();
        if (breathe) StartBreathe();
    }

    private void OnDisable()
    {
        transform.DOKill();
        transform.localScale = baseScale;
        if (rect != null && Sink) rect.anchoredPosition = basePosition;
        pressed = false;
        hovering = false;
    }

    private void StartBreathe()
    {
        if (pressed) return;
        if (!breathe && !(HoverBreathe && hovering)) return;

        transform.DOKill();
        transform.localScale = baseScale;
        transform.DOScale(baseScale * breatheAmount, 1.1f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovering = true;
        if (HoverBreathe && !pressed && (button == null || button.interactable)) StartBreathe();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (button != null && !button.interactable) return;

        pressed = true;
        transform.DOKill();
        transform.DOScale(baseScale * pressedScale, 0.06f).SetUpdate(true).SetLink(gameObject);
        if (Sink && rect != null)
        {
            rect.DOAnchorPos(basePosition + new Vector2(0f, -8f), 0.06f).SetUpdate(true).SetLink(gameObject);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Release();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovering = false;

        if (pressed)
        {
            Release();
        }
        else if (HoverBreathe && !breathe)
        {
            // Üzerinden çıkınca nefes alma biter, normal boyuta döner.
            transform.DOKill();
            transform.DOScale(baseScale, 0.15f).SetUpdate(true).SetLink(gameObject);
        }
    }

    private void Release()
    {
        if (!pressed) return;
        pressed = false;

        transform.DOKill();
        if (Sink && rect != null)
        {
            rect.DOAnchorPos(basePosition, 0.2f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
        }
        transform.DOScale(baseScale, 0.25f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject)
            .OnComplete(StartBreathe);
    }
}

