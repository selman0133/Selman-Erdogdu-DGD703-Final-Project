using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

// İlk oyunda gösterilen kısa "How to Play" kartı. Tamamen kodla çizilir, sahneye dokunmaz.
public static class TutorialPanel
{
    private const string SeenKey = "TutorialSeen";

    // Açıkken oyuncu değneği sürükleyemez.
    public static bool Open { get; private set; }

    public static bool ShouldShow
    {
        get { return PlayerPrefs.GetInt(SeenKey, 0) == 0; }
    }

    // Sahne yeniden yüklenince statik bayrak sıfırlanır.
    public static void ResetOpenState()
    {
        Open = false;
    }

    public static void ResetSeen()
    {
        PlayerPrefs.DeleteKey(SeenKey);
        PlayerPrefs.Save();
    }

    public static void Show(Transform canvasRoot, TMP_FontAsset font)
    {
        if (canvasRoot == null || Open) return;
        if (UIKit.Font == null) UIKit.Font = font;

        Open = true;

        RectTransform root = UIKit.MakeRect("Tutorial", canvasRoot, Vector2.zero, Vector2.zero);
        UIKit.Stretch(root);
        root.SetAsLastSibling();
        CanvasGroup group = root.gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;

        Image dim = UIKit.MakeImage("Dim", root, Vector2.zero, Vector2.zero, null, new Color(0.02f, 0.06f, 0.16f, 0.78f), false);
        UIKit.Stretch(dim.rectTransform);
        dim.raycastTarget = true;

        RectTransform card = UIKit.MakeRect("Card", root, new Vector2(0f, 20f), new Vector2(860f, 980f));
        UIKit.MakeImage("Border", card, Vector2.zero, new Vector2(860f, 980f), ResultPanelStyler.BigPanel, Color.white, true);
        UIKit.MakeImage("Body", card, Vector2.zero, new Vector2(828f, 948f), ResultPanelStyler.BigPanel, new Color(0.1f, 0.3f, 0.58f, 1f), true);
        UIKit.MakeImage("Inner", card, Vector2.zero, new Vector2(784f, 904f), ResultPanelStyler.BigPanel, new Color(0.14f, 0.4f, 0.74f, 1f), true);

        UIKit.MakeImage("RibbonBorder", card, new Vector2(0f, 400f), new Vector2(700f, 190f), ResultPanelStyler.BigPanel, Color.white, true);
        UIKit.MakeImage("Ribbon", card, new Vector2(0f, 400f), new Vector2(678f, 168f), ResultPanelStyler.BigPanel, new Color(0.2f, 0.7f, 0.32f, 1f), true);
        TMP_Text title = UIKit.MakeText("Title", card, new Vector2(0f, 400f), new Vector2(640f, 150f), "How to Play", 84f, Color.white);
        UIKit.Outlined(title);

        string[] lines =
        {
            "Drag the wand to push the shapes.",
            "Sort each colour to its own side.",
            "Wrong side = lose a heart. Watch your moves!"
        };

        for (int i = 0; i < lines.Length; i++)
        {
            float y = 215f - i * 210f;

            Image badge = UIKit.MakeImage("Badge" + (i + 1), card, new Vector2(-320f, y), new Vector2(110f, 110f), ShapeSprites.Circle, UIKit.Gold, false);
            UIKit.AddOutline(badge.gameObject, UIKit.Navy, 3f);
            TMP_Text number = UIKit.MakeText("Number", badge.transform, Vector2.zero, new Vector2(110f, 110f), (i + 1).ToString(), 66f, Color.white);
            UIKit.Outlined(number);

            TMP_Text line = UIKit.MakeText("Line" + (i + 1), card, new Vector2(80f, y), new Vector2(560f, 190f), lines[i], 50f, Color.white);
            line.alignment = TextAlignmentOptions.Left;
            line.textWrappingMode = TextWrappingModes.Normal;
            UIKit.Outlined(line);
        }

        Button ok = UIKit.MakeButton("GotItButton", card, new Vector2(0f, -385f), new Vector2(520f, 110f), new Color(0.2f, 0.78f, 0.32f, 1f), "Got it!", 58f);
        TMP_Text okLabel = ok.GetComponentInChildren<TMP_Text>();
        if (okLabel != null) UIKit.Outlined(okLabel);
        PressScale press = ok.GetComponent<PressScale>();
        if (press != null) press.Sink = true;

        ok.onClick.AddListener(() =>
        {
            PlayerPrefs.SetInt(SeenKey, 1);
            PlayerPrefs.Save();
            ok.interactable = false;
            group.blocksRaycasts = false;
            Open = false;
            card.DOScale(0.8f, 0.12f).SetEase(Ease.InBack).SetUpdate(true).SetLink(root.gameObject);
            group.DOFade(0f, 0.12f).SetUpdate(true).SetLink(root.gameObject)
                .OnComplete(() => Object.Destroy(root.gameObject));
        });

        card.localScale = Vector3.one * 0.8f;
        group.DOFade(1f, 0.2f).SetUpdate(true).SetLink(root.gameObject);
        card.DOScale(1f, 0.28f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(root.gameObject);
    }
}
