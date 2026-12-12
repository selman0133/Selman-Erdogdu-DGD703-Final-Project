using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

// Şekil değnekle itilir. Hareketini (hız, çarpışma) GameManager yönetir;
// bu script şeklin bilgilerini ve geri dönme / reddetme / yerleşme animasyonlarını tutar.
public class ShapeItem : MonoBehaviour
{
    private Image image;
    private Color baseColor;
    private Vector3 homePosition;

    public int ColorIndex { get; private set; }
    public float Radius { get; private set; }
    public bool IsLocked { get; private set; }

    // Değnekle itilince kayma hızı (GameManager günceller).
    public Vector2 Velocity;

    // Serbest: yerleşmemiş ve geri dönme animasyonunda olmayan şekil.
    public bool IsFree
    {
        get { return !IsLocked; }
    }

    public void Setup(GameManager owner, int colorIndex, Color color, Vector3 home, float radius)
    {
        ColorIndex = colorIndex;
        baseColor = color;
        homePosition = home;
        Radius = radius;
        image = GetComponent<Image>();
    }

    // Bölge dışına çıktı: hamle harcanmadan geri döner.
    public void ReturnHome()
    {
        DOTween.Kill(transform);
        Velocity = Vector2.zero;
        transform.localScale = Vector3.one;
        IsLocked = true;
        transform.DOLocalMove(homePosition, 0.3f)
            .SetEase(Ease.OutBack)
            .SetUpdate(true)
            .SetLink(gameObject)
            .OnComplete(() => IsLocked = false);
    }

    // Yanlış bölge: kırmızı yanıp söner ve ortaya geri döner.
    public void Reject()
    {
        DOTween.Kill(transform);
        DOTween.Kill(image);
        Velocity = Vector2.zero;
        transform.localScale = Vector3.one;
        IsLocked = true;

        Sequence sequence = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
        sequence.Append(image.DOColor(Color.red, 0.12f));
        sequence.Append(transform.DOLocalMove(homePosition, 0.35f).SetEase(Ease.OutBack));
        sequence.Join(image.DOColor(baseColor, 0.35f));
        sequence.OnComplete(() => IsLocked = false);
    }

    // Doğru bölge: yerine oturur ve kilitlenir.
    public void LockAt(Vector3 slotPosition)
    {
        DOTween.Kill(transform);
        Velocity = Vector2.zero;
        IsLocked = true;
        image.raycastTarget = false;

        Sequence sequence = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
        sequence.Append(transform.DOLocalMove(slotPosition, 0.25f).SetEase(Ease.OutBack));
        sequence.Join(transform.DOScale(0.9f, 0.25f));
    }
}