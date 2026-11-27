using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonPressEffect : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [Header("Basılınca Hareket Ayarları")]
    [SerializeField] private float pressOffsetY = -8f; // Eksi değer aşağı/içeri hamle verir
    [SerializeField] private float pressScale = 0.97f; // İstersen hafif küçülme (1f yaparsan sabit kalır)

    private RectTransform _rectTransform;
    private Vector2 _originalAnchoredPos;
    private Vector3 _originalScale;
    private bool _isPressed;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _originalAnchoredPos = _rectTransform.anchoredPosition;
        _originalScale = _rectTransform.localScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _isPressed = true;
        _rectTransform.anchoredPosition = _originalAnchoredPos + new Vector2(0f, pressOffsetY);
        _rectTransform.localScale = _originalScale * pressScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!_isPressed) return;
        ResetVisual();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // Basılı tutarken parmağı/fareyi butonun dışına kaydırırsa takılı kalmasın
        if (!_isPressed) return;
        ResetVisual();
    }

    private void ResetVisual()
    {
        _isPressed = false;
        _rectTransform.anchoredPosition = _originalAnchoredPos;
        _rectTransform.localScale = _originalScale;
    }
}