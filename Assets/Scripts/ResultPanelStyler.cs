using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Level Completed / Level Failed ekranlarını Lumi temasına uygun, kartlı bir tasarıma çevirir.
// Sahnedeki mevcut nesneleri (TitleText, Coins, butonlar) korur; sadece arkalarına kart/şerit/yıldız ekler ve yerleştirir.
public static class ResultPanelStyler
{
    private static readonly Color Dim = new Color(0.03f, 0.08f, 0.2f, 0.88f);

    private static Sprite bigPanel;

    // Büyük köşe yarıçaplı 9-slice panel (kart çok kare durmasın diye).
    public static Sprite BigPanel
    {
        get
        {
            if (bigPanel != null) return bigPanel;

            const int size = 160;
            const float radius = 70f;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color32[] pixels = new Color32[size * size];
            float half = size / 2f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Max(Mathf.Abs(x + 0.5f - half) - (half - radius), 0f);
                    float dy = Mathf.Max(Mathf.Abs(y + 0.5f - half) - (half - radius), 0f);
                    float alpha = Mathf.Clamp01(radius - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
                }
            }

            texture.SetPixels32(pixels);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            texture.Apply();

            bigPanel = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect, new Vector4(72f, 72f, 72f, 72f));
            return bigPanel;
        }
    }

    public static void Apply(PopupPanel panel, bool win)
    {
        if (panel == null) return;

        Transform window = panel.transform.Find("Window");
        if (window == null || window.Find("ResultCard") != null) return;

        Image windowImage = window.GetComponent<Image>();
        if (windowImage != null) windowImage.color = Dim;

        Color accent = win ? new Color(1f, 0.78f, 0.15f, 1f) : new Color(0.95f, 0.35f, 0.3f, 1f);
        Color ribbonColor = win ? new Color(0.2f, 0.7f, 0.32f, 1f) : new Color(0.82f, 0.2f, 0.2f, 1f);

        // --- Arka plan parçaları (en alta eklenir) ---
        Image border = UIKit.MakeImage("ResultCard", window, new Vector2(0f, -20f), new Vector2(912f, 1132f), BigPanel, Color.white, true);
        Image body = UIKit.MakeImage("CardBody", window, new Vector2(0f, -20f), new Vector2(880f, 1100f), BigPanel, new Color(0.1f, 0.3f, 0.58f, 1f), true);
        Image inner = UIKit.MakeImage("CardInner", window, new Vector2(0f, -20f), new Vector2(836f, 1056f), BigPanel, new Color(0.14f, 0.4f, 0.74f, 1f), true);
        Image ribbonBorder = UIKit.MakeImage("RibbonBorder", window, new Vector2(0f, 310f), new Vector2(812f, 332f), BigPanel, Color.white, true);
        Image ribbon = UIKit.MakeImage("Ribbon", window, new Vector2(0f, 310f), new Vector2(790f, 310f), BigPanel, ribbonColor, true);
        // Ödül kutusu, kurdele ile (alttaki) buton arasında eşit boşlukla ortalanır.
        float ribbonBottom = 310f - 166f;
        float buttonTop = -301f + 55f;
        float rewardY = Mathf.Round((ribbonBottom + buttonTop) / 2f);

        Image reward = UIKit.MakeImage("RewardPanel", window, new Vector2(0f, rewardY), new Vector2(660f, 320f), BigPanel, new Color(0.06f, 0.18f, 0.4f, 0.75f), true);

        Image[] order = { border, body, inner, ribbonBorder, ribbon, reward };
        for (int i = 0; i < order.Length; i++) order[i].transform.SetSiblingIndex(i);

        // --- Yıldızlar (kartın üst kenarında) ---
        Color star = win ? UIKit.Gold : new Color(0.5f, 0.56f, 0.66f, 1f);
        RectTransform[] starObjects =
        {
            MakeStar(window, new Vector2(-190f, 548f), 120f, 14f, star),
            MakeStar(window, new Vector2(0f, 585f), 160f, 0f, star),
            MakeStar(window, new Vector2(190f, 548f), 120f, -14f, star)
        };

        // Kazanınca yıldızlar sırayla efektle yerine gelir
        if (win)
        {
            StarPop pop = panel.gameObject.AddComponent<StarPop>();
            pop.Setup(panel, starObjects);
        }

        // --- Mevcut nesneleri yerleştir ---
        Transform title = window.Find("TitleText");
        if (title != null)
        {
            title.SetAsLastSibling();
            Center((RectTransform)title, new Vector2(0f, 310f));
            TMP_Text text = title.GetComponent<TMP_Text>();
            if (text != null)
            {
                text.color = Color.white;
                text.alignment = TextAlignmentOptions.Center;
                text.enableAutoSizing = true;
                text.fontSizeMin = 40f;
                text.fontSizeMax = 104f;
                text.textWrappingMode = TextWrappingModes.Normal;
                ((RectTransform)title).sizeDelta = new Vector2(700f, 270f);
                UIKit.Outlined(text);
            }
        }

        Transform coins = window.Find("Coins");
        if (coins != null) Center((RectTransform)coins, new Vector2(0f, rewardY));

        if (win)
        {
            Center(window.Find("ContinueButton"), new Vector2(0f, -301f));
            StyleActionButton(window.Find("ContinueButton"), "Continue");
            BuildWinMainMenuButton(window);
            BindContinueToNextLevel(window.Find("ContinueButton"));
        }
        else
        {
            Center(window.Find("TryAgainButton"), new Vector2(0f, -301f));
            StyleActionButton(window.Find("TryAgainButton"), "Try again");
            StyleMainMenuButton(window.Find("MainMenuButton"));
        }
    }

    private static void StyleMainMenuButton(Transform button)
    {
        if (button == null) return;

        RectTransform rt = (RectTransform)button;
        Center(rt, new Vector2(0f, -441f));
        rt.sizeDelta = ButtonSize;

        // Basınca içeri çökme hissi
        PressScale press = button.GetComponent<PressScale>();
        if (press == null) press = button.gameObject.AddComponent<PressScale>();
        press.Sink = true;

        Image image = button.GetComponent<Image>();
        if (image != null)
        {
            image.sprite = UIKit.Panel;
            image.type = Image.Type.Sliced;
            image.color = new Color(0.3f, 0.72f, 0.98f, 1f);
            UIKit.AddOutline(button.gameObject, new Color(0.1f, 0.3f, 0.6f, 1f), 4f);
        }

        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        if (label != null)
        {
            label.enableAutoSizing = false;
            label.fontSize = 58f;
            label.color = Color.white;
            UIKit.Outlined(label);
        }
    }

    // Win ekranına, Level Failed'deki gibi Main Menu butonu ekler (sahnede böyle bir buton yok).
    // Continue sahnede ana menüye bağlı; kaldırıp sıradaki levele bağlar.
    private static void BindContinueToNextLevel(Transform continueButton)
    {
        if (continueButton == null) return;
        Button button = continueButton.GetComponent<Button>();
        GameManager manager = Object.FindFirstObjectByType<GameManager>();
        if (button == null || manager == null) return;

        button.onClick.RemoveAllListeners();
        for (int i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
        {
            button.onClick.SetPersistentListenerState(i, UnityEngine.Events.UnityEventCallState.Off);
        }
        button.onClick.AddListener(manager.NextLevel);
    }

    private static void BuildWinMainMenuButton(Transform window)
    {
        if (window.Find("MainMenuButton") != null) return;

        Button button = UIKit.MakeButton("MainMenuButton", window, new Vector2(0f, -441f), ButtonSize,
            new Color(0.3f, 0.72f, 0.98f, 1f), "Main Menu", 58f);

        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        if (label != null) UIKit.Outlined(label);

        PressScale press = button.GetComponent<PressScale>();
        if (press != null) press.Sink = true;

        GameManager manager = Object.FindFirstObjectByType<GameManager>();
        if (manager != null) button.onClick.AddListener(manager.GoToMainMenu);
    }

    private static readonly Vector2 ButtonSize = new Vector2(520f, 110f);

    // Try again / Continue: Main Menu ile aynı boyut ve stilde, kodla çizilir (nefes yok, basınca çöker).
    private static void StyleActionButton(Transform button, string label)
    {
        if (button == null) return;

        ButtonBreathe breathe = button.GetComponent<ButtonBreathe>();
        if (breathe != null)
        {
            breathe.Stop();
            Object.Destroy(breathe);
        }

        RectTransform rt = (RectTransform)button;
        rt.sizeDelta = ButtonSize;

        // Sprite'a gömülü yazı esnediği için bu buton çalışırken kodla çizilir; çocuk görselleri sadece kapatılır.
        Image[] images = button.GetComponentsInChildren<Image>(true);
        for (int i = 0; i < images.Length; i++)
        {
            if (images[i].gameObject != button.gameObject) images[i].enabled = false;
        }
        TMP_Text[] oldTexts = button.GetComponentsInChildren<TMP_Text>(true);
        for (int i = 0; i < oldTexts.Length; i++) oldTexts[i].enabled = false;

        Image image = button.GetComponent<Image>();
        if (image != null)
        {
            image.sprite = UIKit.Panel;
            image.type = Image.Type.Sliced;
            image.color = new Color(0.2f, 0.78f, 0.32f, 1f);
            UIKit.AddOutline(button.gameObject, new Color(0.05f, 0.35f, 0.12f, 1f), 4f);
        }

        TMP_Text text = UIKit.MakeText("CodeLabel", button, Vector2.zero, ButtonSize, label, 58f, Color.white);
        Transform mainMenu = button.parent.Find("MainMenuButton");
        Transform titleText = button.parent.Find("TitleText");
        TMP_Text fontSource = null;
        if (mainMenu != null) fontSource = mainMenu.GetComponentInChildren<TMP_Text>(true);
        if (fontSource == null && titleText != null) fontSource = titleText.GetComponent<TMP_Text>();
        if (fontSource != null) text.font = fontSource.font;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        UIKit.Outlined(text);

        PressScale press = button.GetComponent<PressScale>();
        if (press == null) press = button.gameObject.AddComponent<PressScale>();
        press.Sink = true;
    }

    private static RectTransform MakeStar(Transform parent, Vector2 position, float size, float rotation, Color color)
    {
        RectTransform holder = UIKit.MakeRect("StarHolder", parent, position, new Vector2(size, size));
        holder.localRotation = Quaternion.Euler(0f, 0f, rotation);
        UIKit.MakeImage("StarOutline", holder, Vector2.zero, new Vector2(size * 1.18f, size * 1.18f), ShapeSprites.Star, new Color(0.08f, 0.2f, 0.4f, 1f), false);
        UIKit.MakeImage("Star", holder, Vector2.zero, new Vector2(size, size), ShapeSprites.Star, color, false);
        holder.SetSiblingIndex(6);
        return holder;
    }

    private static void Center(Transform target, Vector2 position)
    {
        if (target == null) return;
        RectTransform rt = (RectTransform)target;
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = position;
    }
}




