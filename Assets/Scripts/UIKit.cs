using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

// Mağaza, Leaderboard ve alt bar için ortak, kodla kurulan arayüz parçaları.
public static class UIKit
{
    private static TMP_FontAsset font;

    // Projenin ana fontu (Fredoka Bold). Atanmamışsa yüklü fontlar arasından bulunur.
    public static TMP_FontAsset Font
    {
        get
        {
            if (font == null)
            {
                TMP_FontAsset[] all = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
                for (int i = 0; i < all.Length && font == null; i++)
                {
                    if (all[i] != null && all[i].name.IndexOf("Fredoka", System.StringComparison.OrdinalIgnoreCase) >= 0) font = all[i];
                }
            }
            return font;
        }
        set
        {
            // Dışarıdan sadece Fredoka verilirse kabul edilir; böylece tüm yazılar aynı fontta kalır.
            if (font == null && value != null && value.name.IndexOf("Fredoka", System.StringComparison.OrdinalIgnoreCase) >= 0) font = value;
        }
    }
    public static Sprite CoinSprite;
    public static Sprite CloseSprite;
    public static Color CloseColor = Color.white;

    public static readonly Color Navy = new Color(0.12f, 0.23f, 0.42f, 1f);
    public static readonly Color Sky = new Color(0.66f, 0.86f, 1f, 1f);
    public static readonly Color Blue = new Color(0.18f, 0.5f, 0.9f, 1f);
    public static readonly Color DeepBlue = new Color(0.14f, 0.38f, 0.72f, 1f);
    public static readonly Color Gold = new Color(1f, 0.76f, 0.1f, 1f);
    public static readonly Color Green = new Color(0.18f, 0.72f, 0.3f, 1f);
    public static readonly Color Grey = new Color(0.55f, 0.6f, 0.68f, 1f);
    public static readonly Color Red = new Color(0.9f, 0.3f, 0.25f, 1f);

    private static Sprite panel;

    // 9-slice yuvarlatılmış köşeli panel sprite'ı.
    public static Sprite Panel
    {
        get
        {
            if (panel != null) return panel;

            const int size = 64;
            const float radius = 22f;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color32[] pixels = new Color32[size * size];
            float half = size / 2f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Max(Mathf.Abs(x + 0.5f - half) - (half - radius), 0f);
                    float dy = Mathf.Max(Mathf.Abs(y + 0.5f - half) - (half - radius), 0f);
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(radius - distance + 0.5f);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
                }
            }

            texture.SetPixels32(pixels);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            texture.Apply();

            panel = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect, new Vector4(24f, 24f, 24f, 24f));
            return panel;
        }
    }

    // ---------- Temel parçalar ----------

    public static void Place(RectTransform rt, Vector2 position, Vector2 size)
    {
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
    }

    public static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    public static RectTransform MakeRect(string name, Transform parent, Vector2 position, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        RectTransform rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        Place(rt, position, size);
        return rt;
    }

    public static Image MakeImage(string name, Transform parent, Vector2 position, Vector2 size, Sprite sprite, Color color, bool sliced)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        RectTransform rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        Place(rt, position, size);

        Image image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
        image.raycastTarget = false;
        return image;
    }

    public static TMP_Text MakeText(string name, Transform parent, Vector2 position, Vector2 size, string text, float fontSize, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        RectTransform rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        Place(rt, position, size);

        TMP_Text label = go.GetComponent<TMP_Text>();
        if (Font != null) label.font = Font;
        label.text = text;
        label.fontSize = fontSize;
        label.color = color;
        label.alignment = TextAlignmentOptions.Center;
        label.fontStyle = FontStyles.Bold;
        label.characterSpacing = 0f;
        label.raycastTarget = false;
        return label;
    }

    public static Outline AddOutline(GameObject go, Color color, float distance)
    {
        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = color;
        outline.effectDistance = new Vector2(distance, -distance);
        return outline;
    }

    // Beyaz yazı + lacivert kenar (başlıklar için).
    public static void Outlined(TMP_Text text)
    {
        text.outlineColor = (Color32)Navy;
        text.outlineWidth = 0.25f;
    }

    private static void StyleButton(Button button, Image image)
    {
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;

        // Üzerine gelince kararır, basınca daha da kararır.
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
        colors.pressedColor = new Color(0.66f, 0.66f, 0.66f, 1f);
        colors.selectedColor = Color.white;
        colors.disabledColor = new Color(0.8f, 0.8f, 0.8f, 1f);
        colors.fadeDuration = 0.1f;
        button.colors = colors;
    }

    // Butonu beklerken yavaşça nefes aldırır (ana eylem butonları için).
    public static void Breathe(Button button)
    {
        if (button == null) return;
        PressScale press = button.GetComponent<PressScale>();
        if (press != null) press.Breathe = true;
    }

    public static Button MakeButton(string name, Transform parent, Vector2 position, Vector2 size, Color color, string label, float fontSize)
    {
        Image image = MakeImage(name, parent, position, size, Panel, color, true);
        image.raycastTarget = true;
        AddOutline(image.gameObject, Navy, 3f);

        Button button = image.gameObject.AddComponent<Button>();
        StyleButton(button, image);
        image.gameObject.AddComponent<PressScale>();

        if (label != null)
        {
            MakeText("Label", image.transform, Vector2.zero, size, label, fontSize, Color.white);
        }
        return button;
    }

    // Daire şeklinde buton (örn. kapatma X'i).
    public static Button MakeRoundButton(string name, Transform parent, Vector2 position, float size, Color color, string label, float fontSize)
    {
        Image image = MakeImage(name, parent, position, new Vector2(size, size), ShapeSprites.Circle, color, false);
        image.raycastTarget = true;
        AddOutline(image.gameObject, Navy, 3f);

        Button button = image.gameObject.AddComponent<Button>();
        StyleButton(button, image);
        image.gameObject.AddComponent<PressScale>();

        MakeText("Label", image.transform, new Vector2(0f, 2f), new Vector2(size, size), label, fontSize, Color.white);
        return button;
    }

    public static void MakeCoinIcon(Transform parent, Vector2 position, float size)
    {
        Image coin = MakeImage("CoinIcon", parent, position, new Vector2(size, size),
            CoinSprite != null ? CoinSprite : ShapeSprites.Circle, CoinSprite != null ? Color.white : Gold, false);
        if (CoinSprite != null)
        {
            coin.preserveAspect = true;
        }
        else
        {
            AddOutline(coin.gameObject, new Color(0.7f, 0.45f, 0f, 1f), 3f);
        }
    }

    // ---------- Sayfa iskeleti ----------

    // Gökyüzü arka planı, bulutlar ve üstte başlık çubuğu olan tam ekran sayfa.
    public static RectTransform MakePage(string name, Transform parent, string title, System.Action onClose, out CanvasGroup group)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
        RectTransform page = (RectTransform)go.transform;
        page.SetParent(parent, false);
        Stretch(page);
        group = go.GetComponent<CanvasGroup>();

        Image background = go.GetComponent<Image>();
        background.color = Sky;
        background.raycastTarget = true;

        // Başlık çubuğu
        GameObject headerGo = new GameObject("Header", typeof(RectTransform), typeof(Image));
        RectTransform header = (RectTransform)headerGo.transform;
        header.SetParent(page, false);
        header.anchorMin = new Vector2(0f, 1f);
        header.anchorMax = new Vector2(1f, 1f);
        header.pivot = new Vector2(0.5f, 1f);
        header.anchoredPosition = Vector2.zero;
        header.sizeDelta = new Vector2(0f, 170f);
        Image headerImage = headerGo.GetComponent<Image>();
        headerImage.color = Blue;
        headerImage.raycastTarget = false;

        Image line = MakeImage("HeaderLine", header, new Vector2(0f, -81f), new Vector2(0f, 8f), null, Navy, false);
        line.rectTransform.anchorMin = new Vector2(0f, 0f);
        line.rectTransform.anchorMax = new Vector2(1f, 0f);
        line.rectTransform.pivot = new Vector2(0.5f, 0f);
        line.rectTransform.anchoredPosition = Vector2.zero;
        line.rectTransform.sizeDelta = new Vector2(0f, 8f);

        TMP_Text titleText = MakeText("Title", header, new Vector2(0f, 6f), new Vector2(700f, 130f), title, 92f, Color.white);
        Outlined(titleText);

        if (onClose != null)
        {
            RectTransform closeHolder = MakeRect("CloseHolder", header, Vector2.zero, new Vector2(110f, 110f));
            closeHolder.anchorMin = new Vector2(1f, 0.5f);
            closeHolder.anchorMax = new Vector2(1f, 0.5f);
            closeHolder.anchoredPosition = new Vector2(-85f, 4f);

            Button close;
            if (CloseSprite != null)
            {
                // Settings penceresindeki kapatma butonuyla aynı görsel
                Image closeImage = MakeImage("CloseButton", closeHolder, Vector2.zero, new Vector2(120f, 120f), CloseSprite, CloseColor, false);
                closeImage.preserveAspect = true;
                closeImage.raycastTarget = true;
                close = closeImage.gameObject.AddComponent<Button>();
                StyleButton(close, closeImage);
                closeImage.gameObject.AddComponent<PressScale>();
            }
            else
            {
                close = MakeRoundButton("CloseButton", closeHolder, Vector2.zero, 110f, Red, "X", 62f);
            }
            close.onClick.AddListener(() =>
            {
                Click();
                onClose();
            });
        }

        return page;
    }

    // ---------- Animasyon / ses ----------

    public static void FadeIn(CanvasGroup group)
    {
        DOTween.Kill(group);
        DOTween.Kill(group.transform);
        group.gameObject.SetActive(true);
        group.alpha = 0f;
        group.transform.localScale = Vector3.one * 0.92f;
        group.DOFade(1f, 0.2f).SetUpdate(true).SetLink(group.gameObject);
        group.transform.DOScale(1f, 0.28f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(group.gameObject);
    }

    // Kapanırken hızlıca küçülerek kaybolur.
    public static void FadeOut(CanvasGroup group)
    {
        if (!group.gameObject.activeSelf) return;
        DOTween.Kill(group);
        DOTween.Kill(group.transform);
        group.DOFade(0f, 0.11f).SetUpdate(true).SetLink(group.gameObject);
        group.transform.DOScale(0.8f, 0.11f).SetEase(Ease.InBack).SetUpdate(true).SetLink(group.gameObject)
            .OnComplete(() =>
            {
                group.gameObject.SetActive(false);
                group.transform.localScale = Vector3.one;
            });
    }

    public static void Punch(Transform target)
    {
        target.DOKill(true);
        target.DOPunchScale(Vector3.one * 0.1f, 0.25f, 8, 0.8f).SetUpdate(true).SetLink(target.gameObject);
    }

    public static void Click()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
    }
}


