using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

// Ana menünün alt barı: Shop - Home - Leaderboard sekmeleri.
// Sekmeler tam ekran sayfa açar (Shop ve Leaderboard), Home mevcut ana menüdür.
// Bar, sayfalar ve ikonlar kodla çizilir; sahnede ShopPanel'in olduğu objeye otomatik eklenir.
public class MenuNav : MonoBehaviour
{
    [Header("Opsiyonel: kendi ikonların (boşsa kodla çizilir)")]
    [SerializeField] private Sprite shopIcon;
    [SerializeField] private Sprite homeIcon;
    [SerializeField] private Sprite trophyIcon;

    private enum Tab { Shop = 0, Home = 1, Board = 2 }

    private class Slot
    {
        public RectTransform Icon;
        public TMP_Text Label;
        public Image Highlight;
    }

    private const float BarHeight = 210f;

    private static readonly Color Cream = new Color(1f, 0.95f, 0.82f, 1f);
    private static readonly Color RoofRed = new Color(0.9f, 0.22f, 0.22f, 1f);
    private static readonly Color GoldDark = new Color(0.93f, 0.62f, 0.05f, 1f);

    private readonly Slot[] slots = new Slot[3];
    private ShopPanel shop;
    private CanvasGroup boardGroup;
    private Tab current = Tab.Home;

    private static Transform FindDeep(Transform root, string name)
    {
        for (int i = 0; i < root.childCount; i++)
        {
            Transform child = root.GetChild(i);
            if (child.name == name) return child;
            Transform found = FindDeep(child, name);
            if (found != null) return found;
        }
        return null;
    }

    private void Start()
    {
        // LEVEL butonu biraz daha büyük (nefes alma animasyonu bozulmadan)
        Canvas rootCanvas = GetComponentInParent<Canvas>();
        if (rootCanvas == null) rootCanvas = FindFirstObjectByType<Canvas>();
        Transform levelButton = rootCanvas != null ? FindDeep(rootCanvas.rootCanvas.transform, "LevelButton") : null;
        if (levelButton != null)
        {
            ButtonBreathe breathe = levelButton.GetComponent<ButtonBreathe>();
            if (breathe != null) breathe.ScaleBase(1.15f);
            else levelButton.localScale *= 1.15f;
        }

        ButtonFX.InstallAll();
    }

    private void Awake()
    {
        shop = GetComponent<ShopPanel>();

        UIKit.Font = shop != null ? shop.Font : null;
        if (UIKit.Font == null)
        {
            TMP_Text any = FindFirstObjectByType<TMP_Text>();
            if (any != null) UIKit.Font = any.font;
        }
        UIKit.CoinSprite = shop != null ? shop.CoinSprite : null;

        // Shop kapatma butonu, Settings'teki BackButton ile aynı görseli kullansın
        SettingsPanel settingsForIcon = FindFirstObjectByType<SettingsPanel>(FindObjectsInactive.Include);
        if (settingsForIcon != null)
        {
            Transform back = FindDeep(settingsForIcon.transform, "BackButton");
            Image backImage = back != null ? back.GetComponent<Image>() : null;
            if (backImage != null && backImage.sprite != null)
            {
                UIKit.CloseSprite = backImage.sprite;
                UIKit.CloseColor = backImage.color;
            }
        }

        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null) canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;
        Transform canvasTransform = canvas.rootCanvas.transform;

        // Settings penceresi bar ve sayfaların ÜSTÜNDE kalsın diye onun sırasını buluruz.
        int settingsIndex = -1;
        SettingsPanel settings = FindFirstObjectByType<SettingsPanel>(FindObjectsInactive.Include);
        if (settings != null)
        {
            Transform t = settings.transform;
            while (t.parent != null && t.parent != canvasTransform) t = t.parent;
            if (t.parent == canvasTransform) settingsIndex = t.GetSiblingIndex();
        }

        RectTransform pages = UIKit.MakeRect("MenuPages", canvasTransform, Vector2.zero, Vector2.zero);
        UIKit.Stretch(pages);

        if (shop != null) shop.Init(pages, () => Select(Tab.Home));
        BuildBoardPage(pages);

        RectTransform bar = BuildBar(canvasTransform);

        if (settingsIndex >= 0)
        {
            pages.SetSiblingIndex(settingsIndex);
            bar.SetSiblingIndex(settingsIndex + 1);
        }

        ApplyTab(Tab.Home, true);
    }

    // ---------- Alt bar ----------

    private RectTransform BuildBar(Transform parent)
    {
        GameObject barGo = new GameObject("BottomNav", typeof(RectTransform), typeof(Image));
        RectTransform bar = (RectTransform)barGo.transform;
        bar.SetParent(parent, false);
        bar.anchorMin = new Vector2(0f, 0f);
        bar.anchorMax = new Vector2(1f, 0f);
        bar.pivot = new Vector2(0.5f, 0f);
        bar.anchoredPosition = Vector2.zero;
        bar.sizeDelta = new Vector2(0f, BarHeight);

        Image barImage = barGo.GetComponent<Image>();
        barImage.color = UIKit.DeepBlue;
        barImage.raycastTarget = true;

        Image topLine = UIKit.MakeImage("TopLine", bar, Vector2.zero, new Vector2(0f, 10f), null, new Color(0.65f, 0.85f, 1f, 1f), false);
        topLine.rectTransform.anchorMin = new Vector2(0f, 1f);
        topLine.rectTransform.anchorMax = new Vector2(1f, 1f);
        topLine.rectTransform.pivot = new Vector2(0.5f, 1f);
        topLine.rectTransform.anchoredPosition = Vector2.zero;
        topLine.rectTransform.sizeDelta = new Vector2(0f, 10f);

        string[] names = { "Shop", "Home", "Leaderboard" };
        for (int i = 0; i < 3; i++)
        {
            slots[i] = BuildSlot(bar, i, names[i]);
        }

        return bar;
    }

    private Slot BuildSlot(Transform bar, int index, string labelText)
    {
        GameObject slotGo = new GameObject("Tab" + index, typeof(RectTransform), typeof(Image), typeof(Button));
        RectTransform rt = (RectTransform)slotGo.transform;
        rt.SetParent(bar, false);
        rt.anchorMin = new Vector2(index / 3f, 0f);
        rt.anchorMax = new Vector2((index + 1) / 3f, 1f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image hit = slotGo.GetComponent<Image>();
        hit.color = new Color(0f, 0f, 0f, 0f);
        hit.raycastTarget = true;

        Button button = slotGo.GetComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.targetGraphic = hit;
        Tab tab = (Tab)index;
        button.onClick.AddListener(() => Select(tab));
        slotGo.AddComponent<PressScale>();

        Slot slot = new Slot();

        slot.Highlight = UIKit.MakeImage("Highlight", rt, Vector2.zero, Vector2.zero, null, new Color(1f, 1f, 1f, 0f), false);
        UIKit.Stretch(slot.Highlight.rectTransform);
        slot.Highlight.rectTransform.offsetMax = new Vector2(0f, -10f); // üst çizgiyi örtmesin

        slot.Icon = UIKit.MakeRect("Icon", rt, new Vector2(0f, -4f), new Vector2(140f, 140f));
        if (index == 0) BuildShopIcon(slot.Icon);
        else if (index == 1) BuildHomeIcon(slot.Icon);
        else BuildTrophyIcon(slot.Icon);

        slot.Label = UIKit.MakeText("Label", rt, new Vector2(0f, -84f), new Vector2(340f, 50f), labelText, 38f, Color.white);
        UIKit.Outlined(slot.Label);
        slot.Label.alpha = 0f;

        return slot;
    }

    // ---------- Sekme geçişi ----------

    private void Select(Tab tab)
    {
        if (tab == current) return;
        UIKit.Click();
        ApplyTab(tab, false);
    }

    private void ApplyTab(Tab tab, bool instant)
    {
        current = tab;

        for (int i = 0; i < slots.Length; i++)
        {
            Slot s = slots[i];
            bool on = i == (int)tab;
            float scale = on ? 1.2f : 1f;
            float y = on ? 20f : -4f;
            float labelAlpha = on ? 1f : 0f;
            float highlightAlpha = on ? 0.2f : 0f;

            s.Icon.DOKill();
            s.Label.DOKill();
            s.Highlight.DOKill();

            if (instant)
            {
                s.Icon.localScale = Vector3.one * scale;
                s.Icon.anchoredPosition = new Vector2(0f, y);
                s.Label.alpha = labelAlpha;
                s.Highlight.color = new Color(1f, 1f, 1f, highlightAlpha);
            }
            else
            {
                s.Icon.DOScale(scale, 0.3f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(s.Icon.gameObject);
                s.Icon.DOAnchorPosY(y, 0.3f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(s.Icon.gameObject);
                s.Label.DOFade(labelAlpha, 0.2f).SetUpdate(true).SetLink(s.Label.gameObject);
                s.Highlight.DOFade(highlightAlpha, 0.2f).SetUpdate(true).SetLink(s.Highlight.gameObject);
            }
        }

        if (tab == Tab.Shop)
        {
            if (boardGroup != null) UIKit.FadeOut(boardGroup);
            if (shop != null) shop.Show();
        }
        else if (tab == Tab.Board)
        {
            if (shop != null) shop.Hide();
            if (boardGroup != null) UIKit.FadeIn(boardGroup);
        }
        else
        {
            if (shop != null) shop.Hide();
            if (boardGroup != null) UIKit.FadeOut(boardGroup);
        }
    }

    // ---------- Leaderboard sayfası ----------

    private void BuildBoardPage(Transform pages)
    {
        RectTransform board = UIKit.MakePage("LeaderboardPage", pages, "Leaderboard", null, out boardGroup);

        RectTransform trophy = UIKit.MakeRect("Trophy", board, new Vector2(0f, 190f), new Vector2(140f, 140f));
        trophy.localScale = Vector3.one * 3.2f;
        BuildTrophyIcon(trophy);

        TMP_Text soon = UIKit.MakeText("ComingSoon", board, new Vector2(0f, -110f), new Vector2(950f, 150f), "Coming Soon!", 112f, Color.white);
        UIKit.Outlined(soon);

        TMP_Text sub = UIKit.MakeText("Sub", board, new Vector2(0f, -270f), new Vector2(900f, 130f), "Sort faster than your friends\nand climb the ranks!", 46f, UIKit.Navy);
        sub.fontStyle = FontStyles.Bold;

        board.gameObject.SetActive(false);
    }

    // ---------- Kodla çizilen ikonlar ----------

    private static Image Part(Transform parent, Sprite sprite, Vector2 position, Vector2 size, Color color)
    {
        Image image = UIKit.MakeImage("Part", parent, position, size, sprite, color, false);
        UIKit.AddOutline(image.gameObject, UIKit.Navy, 2.5f);
        return image;
    }

    private static void SingleSprite(Transform parent, Sprite sprite)
    {
        Image image = UIKit.MakeImage("Sprite", parent, Vector2.zero, new Vector2(140f, 140f), sprite, Color.white, false);
        image.preserveAspect = true;
    }

    private void BuildShopIcon(Transform parent)
    {
        if (shopIcon != null) { SingleSprite(parent, shopIcon); return; }

        Sprite box = ShapeSprites.RoundRect;
        Part(parent, box, new Vector2(0f, -24f), new Vector2(104f, 62f), Cream);
        Part(parent, box, new Vector2(-22f, -34f), new Vector2(28f, 40f), new Color(0.25f, 0.5f, 0.85f, 1f));
        Part(parent, box, new Vector2(24f, -28f), new Vector2(30f, 26f), new Color(0.7f, 0.9f, 1f, 1f));

        // Tente: kırmızı-beyaz şeritler ve yuvarlak alt kenar
        for (int i = 0; i < 4; i++)
        {
            Color c = i % 2 == 0 ? RoofRed : Color.white;
            float x = -45f + i * 30f;
            Part(parent, ShapeSprites.Circle, new Vector2(x, 12f), new Vector2(30f, 30f), c);
            Part(parent, box, new Vector2(x, 30f), new Vector2(30f, 40f), c);
        }
    }

    private void BuildHomeIcon(Transform parent)
    {
        if (homeIcon != null) { SingleSprite(parent, homeIcon); return; }

        Sprite box = ShapeSprites.RoundRect;
        Part(parent, box, new Vector2(0f, -22f), new Vector2(96f, 66f), Cream);
        Part(parent, box, new Vector2(0f, -31f), new Vector2(28f, 40f), new Color(0.95f, 0.5f, 0.15f, 1f));
        Part(parent, ShapeSprites.Triangle, new Vector2(0f, 34f), new Vector2(104f, 70f), RoofRed);
    }

    private void BuildTrophyIcon(Transform parent)
    {
        if (trophyIcon != null) { SingleSprite(parent, trophyIcon); return; }

        Sprite box = ShapeSprites.RoundRect;
        Part(parent, ShapeSprites.Circle, new Vector2(-40f, 20f), new Vector2(36f, 36f), GoldDark);
        Part(parent, ShapeSprites.Circle, new Vector2(40f, 20f), new Vector2(36f, 36f), GoldDark);
        Part(parent, box, new Vector2(0f, -58f), new Vector2(62f, 18f), GoldDark);
        Part(parent, box, new Vector2(0f, -38f), new Vector2(18f, 28f), UIKit.Gold);
        Part(parent, ShapeSprites.Circle, new Vector2(0f, 2f), new Vector2(64f, 64f), UIKit.Gold);
        Part(parent, box, new Vector2(0f, 28f), new Vector2(64f, 50f), UIKit.Gold);
    }
}

