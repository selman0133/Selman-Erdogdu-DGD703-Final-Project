using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

// Üzerine gelince buton hafifçe kararır, basınca daha da kararır. Mevcut efektlere dokunmaz, sadece üstüne ekler.
public class HoverDarken : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    private const float HoverShade = 0.82f;
    private const float PressShade = 0.68f;

    private Image[] targets;
    private Color[] baseColors;
    private bool darkened;
    private bool inside;

    private void Capture()
    {
        System.Collections.Generic.List<Image> list = new System.Collections.Generic.List<Image>();

        // Butonun kendi görseli (Unity geçişi kullanmıyorsa) + içindeki tüm ikon/yüzey görselleri
        Button button = GetComponent<Button>();
        // Unity'nin kendi geçişi zaten görünür şekilde karartıyorsa butonun kendi görseline dokunma
        bool ownTint = button != null && button.transition == Selectable.Transition.ColorTint
            && button.colors.highlightedColor.grayscale < button.colors.normalColor.grayscale - 0.05f;
        Image[] all = GetComponentsInChildren<Image>(true);
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i].gameObject == gameObject && ownTint) continue;
            if (all[i].GetComponent<Button>() != null && all[i].gameObject != gameObject) continue; // iç içe başka buton
            list.Add(all[i]);
        }

        targets = list.ToArray();
        baseColors = new Color[targets.Length];
        for (int i = 0; i < targets.Length; i++) baseColors[i] = targets[i].color;
    }

    private bool Interactable()
    {
        Button button = GetComponent<Button>();
        return button == null || button.interactable;
    }

    private float targetShade = 1f;

    private void Shade(float shade)
    {
        if (targets == null) return;

        targetShade = shade;
        // Karartılmış durum, renk tamamen eski haline dönene kadar "darkened" sayılır;
        // böylece hızlı gir-çık hareketlerinde taban renk yeniden (koyulaşmış olarak) okunmaz.
        darkened = true;

        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] == null) continue;
            Color c = baseColors[i];
            Color to = new Color(c.r * shade, c.g * shade, c.b * shade, c.a);
            targets[i].DOKill();
            Tween t = targets[i].DOColor(to, 0.1f).SetUpdate(true).SetLink(targets[i].gameObject);
            if (shade >= 1f && i == 0) t.OnComplete(() => { if (targetShade >= 1f) darkened = false; });
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!Interactable()) return;
        inside = true;
        if (!darkened) Capture();
        Shade(HoverShade);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        inside = false;
        if (darkened) Shade(1f);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!Interactable()) return;
        if (!darkened) Capture();
        Shade(PressShade);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!darkened) return;
        Shade(inside ? HoverShade : 1f);
    }

    private void OnDisable()
    {
        if (targets == null) return;

        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] == null) continue;
            targets[i].DOKill();
            targets[i].color = baseColors[i];
        }

        darkened = false;
        inside = false;
        targetShade = 1f;
    }
}

