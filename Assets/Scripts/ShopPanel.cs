using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

// Mağaza sayfası: değnek ve şekil skinleri coin ile alınır, önizlenir ve onaylanıp (EQUIP) oyunda kullanılır.
// Sayfayı MenuNav (alt bar) kurar ve açar; arayüzün tamamı kodla çizilir.
public class ShopPanel : MonoBehaviour
{
    [Header("Opsiyonel (boşsa kodla çizilir)")]
    [SerializeField] private Sprite wandSprite;     // Değneğin kendi görseli (Classic skin için)
    [SerializeField] private Sprite coinSprite;
    [SerializeField] private TMP_FontAsset font;    // Boşsa sahnedeki ilk TMP yazısının fontu alınır

    public Sprite CoinSprite { get { return coinSprite; } }
    public TMP_FontAsset Font { get { return font; } }

    private static readonly Color PreviewColor = new Color(0.93f, 0.97f, 1f, 1f);
    private static readonly Color CardColor = new Color(0.95f, 0.98f, 1f, 1f);
    private static readonly Color CardOwnedColor = new Color(0.9f, 0.97f, 0.9f, 1f);
    private static readonly Color Wood = new Color(0.65f, 0.42f, 0.22f, 1f);
    private static readonly Color Pink = new Color(0.94f, 0.44f, 0.69f, 1f);
    private static readonly Color Lime = new Color(0.3f, 0.8f, 0.36f, 1f);

    private const int Columns = 3;

    // Oyundaki Wand objesinin boyutu ve uç noktası (GameManager'daki değerlerle aynı).
    private static readonly Vector2 WandRectSize = new Vector2(324f, 330f);
    private static readonly Vector2 WandTipOffset = new Vector2(-19f, 59f);

    private RectTransform page;
    private CanvasGroup group;
    private RectTransform grid;
    private TMP_Text coinLabel;
    private TMP_Text hintLabel;
    private TMP_Text actionLabel;
    private TMP_Text captionLabel;
    private Button actionButton;
    private Image actionImage;
    private Image tabWandImage;
    private Image tabShapeImage;
    private TMP_Text tabWandLabel;
    private TMP_Text tabShapeLabel;
    private TMP_Text shapeCaptionLabel;
    private Image previewWand;
    private readonly Image[] previewShapes = new Image[6];

    private SkinKind activeTab = SkinKind.Wand;
    private readonly int[] selected = new int[2];
    private bool built;

    private void Awake()
    {
        // Sayfayı kuran alt bar yoksa kendisi eklenir (sahnede ekstra kurulum gerekmez).
        if (GetComponent<MenuNav>() == null) gameObject.AddComponent<MenuNav>();
    }

    private void OnEnable()
    {
        GameData.CoinsChanged += OnCoinsChanged;
    }

    private void OnDisable()
    {
        GameData.CoinsChanged -= OnCoinsChanged;
    }

    private void OnCoinsChanged()
    {
        if (built && page.gameObject.activeSelf) RefreshAll();
    }

    // ---------- Aç / kapat ----------

    public void Show()
    {
        selected[(int)SkinKind.Wand] = SkinData.Equipped(SkinKind.Wand);
        selected[(int)SkinKind.Shape] = SkinData.Equipped(SkinKind.Shape);
        activeTab = SkinKind.Wand;

        RefreshAll();
        UIKit.FadeIn(group);
    }

    public void Hide()
    {
        if (!built) return;
        UIKit.FadeOut(group);
    }

    // ---------- Kurulum ----------

    public void Init(Transform parent, System.Action onClose)
    {
        if (built) return;
        built = true;

        page = UIKit.MakePage("ShopPage", parent, "Shop", onClose, out group);

        // Coin hapı (ortada)
        Image pill = UIKit.MakeImage("CoinPill", page, new Vector2(0f, 720f), new Vector2(380f, 90f), UIKit.Panel, UIKit.DeepBlue, true);
        UIKit.AddOutline(pill.gameObject, UIKit.Navy, 3f);
        UIKit.MakeCoinIcon(pill.transform, new Vector2(-125f, 0f), 72f);
        coinLabel = UIKit.MakeText("CoinText", pill.transform, new Vector2(35f, 0f), new Vector2(230f, 90f), "0", 64f, Color.white);

        BuildPreview();

        // Sekmeler
        Button tabWand = UIKit.MakeButton("TabWands", page, new Vector2(-225f, 290f), new Vector2(430f, 80f), UIKit.Blue, "WANDS", 46f);
        tabWand.onClick.AddListener(() => SelectTab(SkinKind.Wand));
        tabWandImage = tabWand.image;
        tabWandLabel = tabWand.GetComponentInChildren<TMP_Text>();

        Button tabShape = UIKit.MakeButton("TabShapes", page, new Vector2(225f, 290f), new Vector2(430f, 80f), UIKit.Blue, "SHAPES", 46f);
        tabShape.onClick.AddListener(() => SelectTab(SkinKind.Shape));
        tabShapeImage = tabShape.image;
        tabShapeLabel = tabShape.GetComponentInChildren<TMP_Text>();

        grid = UIKit.MakeRect("Grid", page, Vector2.zero, Vector2.zero);

        hintLabel = UIKit.MakeText("Hint", page, new Vector2(0f, -472f), new Vector2(900f, 50f), "", 38f, UIKit.Navy);
        hintLabel.fontStyle = FontStyles.Bold;

        Button action = UIKit.MakeButton("ActionButton", page, new Vector2(0f, -600f), new Vector2(860f, 120f), UIKit.Green, "BUY", 60f);
        action.onClick.AddListener(OnActionPressed);
        actionButton = action;
        PressScale actionPress = action.GetComponent<PressScale>();
        if (actionPress != null)
        {
            actionPress.HoverBreathe = true;
            actionPress.Sink = true;
        }
        actionImage = action.image;
        actionLabel = action.GetComponentInChildren<TMP_Text>();

        page.gameObject.SetActive(false);
    }

    private void BuildPreview()
    {
        Image card = UIKit.MakeImage("Preview", page, new Vector2(0f, 505f), new Vector2(900f, 290f), UIKit.Panel, PreviewColor, true);
        UIKit.AddOutline(card.gameObject, UIKit.Navy, 3f);

        previewWand = UIKit.MakeImage("PreviewWand", card.transform, new Vector2(-300f, 15f), new Vector2(40f, 220f), null, Color.white, false);
        UIKit.AddOutline(previewWand.gameObject, UIKit.Navy, 3f);

        for (int i = 0; i < previewShapes.Length; i++)
        {
            int col = i % 3;
            int row = i / 3;
            Image shape = UIKit.MakeImage("PreviewShape" + i, card.transform, new Vector2(40f + col * 135f, 62f - row * 98f), new Vector2(88f, 88f), ShapeSprites.Circle, Color.white, false);
            UIKit.AddOutline(shape.gameObject, UIKit.Navy, 3f);
            previewShapes[i] = shape;
        }

        // Yazılar kendi nesnelerinin tam altında: Wand yazısı değneğin, Shapes yazısı şekillerin altında ortalı.
        captionLabel = UIKit.MakeText("Caption", card.transform, new Vector2(-300f, -118f), new Vector2(380f, 44f), "", 34f, UIKit.Navy);
        shapeCaptionLabel = UIKit.MakeText("ShapeCaption", card.transform, new Vector2(175f, -118f), new Vector2(440f, 44f), "", 34f, UIKit.Navy);
    }

    // ---------- Yenileme ----------

    private void RefreshAll()
    {
        coinLabel.text = GameData.Coins.ToString();
        RefreshTabs();
        RebuildCards();
        RefreshAction();
        RefreshPreview(false);
    }

    private void RefreshTabs()
    {
        bool wands = activeTab == SkinKind.Wand;
        tabWandImage.color = wands ? UIKit.Gold : UIKit.Blue;
        tabShapeImage.color = wands ? UIKit.Blue : UIKit.Gold;
        tabWandLabel.color = wands ? UIKit.Navy : Color.white;
        tabShapeLabel.color = wands ? Color.white : UIKit.Navy;
    }

    private void RefreshPreview(bool pop)
    {
        int wandIndex = selected[(int)SkinKind.Wand];
        int shapeIndex = selected[(int)SkinKind.Shape];

        ApplyWandLook(previewWand, wandIndex, 210f);

        Sprite sprite = SkinData.SpriteFor(SkinData.Shapes[shapeIndex].Style, ShapeSprites.Circle);
        for (int i = 0; i < previewShapes.Length; i++)
        {
            previewShapes[i].sprite = sprite;
            previewShapes[i].color = ((i % 3) + (i / 3)) % 2 == 0 ? Pink : Lime;

            if (pop)
            {
                DOTween.Kill(previewShapes[i].transform);
                previewShapes[i].transform.localScale = Vector3.one;
                previewShapes[i].transform.DOPunchScale(Vector3.one * 0.18f, 0.3f, 8, 0.8f)
                    .SetUpdate(true).SetLink(previewShapes[i].gameObject);
            }
        }

        if (pop)
        {
            DOTween.Kill(previewWand.transform);
            previewWand.transform.localScale = Vector3.one;
            previewWand.transform.DOPunchScale(Vector3.one * 0.15f, 0.3f, 8, 0.8f)
                .SetUpdate(true).SetLink(previewWand.gameObject);
        }

        captionLabel.text = "Wand: " + SkinData.Wands[wandIndex].Name;
        shapeCaptionLabel.text = "Shapes: " + SkinData.Shapes[shapeIndex].Name;
    }

    // Değnek görseli: Classic orijinal sprite, diğerleri kodla çizilen renkli değnek (oyundakiyle aynı).
    private void ApplyWandLook(Image image, int skinIndex, float height)
    {
        RectTransform rt = image.rectTransform;
        if (wandSprite != null)
        {
            image.sprite = skinIndex == 0 ? wandSprite : WandSkinSprites.Build(SkinData.Wands[skinIndex].Tint, WandRectSize, WandTipOffset);
            image.preserveAspect = true;
            float aspect = wandSprite.rect.width / wandSprite.rect.height;
            rt.sizeDelta = new Vector2(height * aspect, height);
            rt.localRotation = Quaternion.identity;
            image.color = Color.white;
        }
        else
        {
            image.sprite = ShapeSprites.RoundRect;
            image.preserveAspect = false;
            rt.sizeDelta = new Vector2(height * 0.15f, height);
            rt.localRotation = Quaternion.Euler(0f, 0f, 25f);
            image.color = skinIndex == 0 ? Wood : SkinData.Wands[skinIndex].Tint;
        }
    }

    private void RebuildCards()
    {
        for (int i = grid.childCount - 1; i >= 0; i--)
        {
            GameObject old = grid.GetChild(i).gameObject;
            old.SetActive(false);
            Destroy(old);
        }

        SkinDef[] list = SkinData.List(activeTab);
        for (int i = 0; i < list.Length; i++)
        {
            BuildCard(activeTab, i);
        }
    }

    private void BuildCard(SkinKind kind, int index)
    {
        SkinDef def = SkinData.List(kind)[index];
        bool owned = SkinData.IsOwned(kind, index);
        bool equipped = SkinData.Equipped(kind) == index;
        bool isSelected = selected[(int)kind] == index;

        int col = index % Columns;
        int row = index / Columns;
        Vector2 pos = new Vector2(-290f + col * 290f, 70f - row * 340f);

        Button card = UIKit.MakeButton("Card" + index, grid, pos, new Vector2(270f, 300f), owned ? CardOwnedColor : CardColor, null, 0f);
        Outline outline = card.GetComponent<Outline>();
        outline.effectColor = isSelected ? UIKit.Gold : new Color(0.6f, 0.72f, 0.85f, 1f);
        outline.effectDistance = isSelected ? new Vector2(6f, -6f) : new Vector2(3f, -3f);
        int captured = index;
        card.onClick.AddListener(() => { UIKit.Click(); SelectCard(kind, captured); });

        // Simge
        Image icon = UIKit.MakeImage("Icon", card.transform, new Vector2(0f, 55f), new Vector2(110f, 110f), null, Color.white, false);
        if (kind == SkinKind.Wand)
        {
            ApplyWandLook(icon, index, 230f);
            icon.rectTransform.anchoredPosition = new Vector2(0f, 50f);
        }
        else
        {
            icon.sprite = SkinData.SpriteFor(def.Style, ShapeSprites.Circle);
            icon.color = Pink;
            UIKit.AddOutline(icon.gameObject, UIKit.Navy, 3f);
        }

        UIKit.MakeText("Name", card.transform, new Vector2(0f, -55f), new Vector2(250f, 50f), def.Name, 42f, UIKit.Navy);

        if (equipped)
        {
            UIKit.MakeText("Status", card.transform, new Vector2(0f, -108f), new Vector2(250f, 50f), "EQUIPPED", 36f, UIKit.Green);
        }
        else if (owned)
        {
            UIKit.MakeText("Status", card.transform, new Vector2(0f, -108f), new Vector2(250f, 50f), "OWNED", 36f, new Color(0.29f, 0.42f, 0.58f, 1f));
        }
        else
        {
            bool canBuy = SkinData.CanAfford(kind, index);
            UIKit.MakeCoinIcon(card.transform, new Vector2(-55f, -108f), 46f);
            TMP_Text price = UIKit.MakeText("Price", card.transform, new Vector2(50f, -108f), new Vector2(130f, 50f), def.Price.ToString(), 44f, canBuy ? UIKit.Navy : UIKit.Red);
            price.alignment = TextAlignmentOptions.Left;
        }
    }

    private void RefreshAction()
    {
        SkinKind kind = activeTab;
        int index = selected[(int)kind];
        SkinDef def = SkinData.List(kind)[index];
        bool owned = SkinData.IsOwned(kind, index);
        bool equipped = SkinData.Equipped(kind) == index;

        if (equipped)
        {
            SetAction("EQUIPPED", UIKit.Grey, false);
            hintLabel.text = "You are using this skin in the game.";
        }
        else if (owned)
        {
            SetAction("EQUIP", UIKit.Blue, true);
            hintLabel.text = "Tap EQUIP to use it in the game.";
        }
        else if (SkinData.CanAfford(kind, index))
        {
            SetAction("BUY  -  " + def.Price + " coins", UIKit.Green, true);
            hintLabel.text = "You can afford this one!";
        }
        else
        {
            int missing = def.Price - GameData.Coins;
            SetAction("NEED " + missing + " MORE", UIKit.Grey, false);
            hintLabel.text = "Win levels to earn 20 coins each!";
        }
    }

    private void SetAction(string label, Color color, bool interactable)
    {
        actionLabel.text = label;
        actionImage.color = color;
        actionButton.interactable = interactable;
    }

    // ---------- Etkileşim ----------

    private void SelectTab(SkinKind kind)
    {
        if (activeTab == kind) return;
        UIKit.Click();
        activeTab = kind;
        RefreshTabs();
        RebuildCards();
        RefreshAction();
    }

    private void SelectCard(SkinKind kind, int index)
    {
        selected[(int)kind] = index;
        RebuildCards();
        RefreshAction();
        RefreshPreview(true);
    }

    private void OnActionPressed()
    {
        SkinKind kind = activeTab;
        int index = selected[(int)kind];

        if (!SkinData.IsOwned(kind, index))
        {
            if (!SkinData.TryBuy(kind, index)) return;

            if (AudioManager.Instance != null) AudioManager.Instance.PlayCoin(1f);
            coinLabel.transform.DOKill(true);
            coinLabel.transform.DOPunchScale(Vector3.one * 0.3f, 0.35f, 8, 0.8f).SetUpdate(true).SetLink(coinLabel.gameObject);
        }
        else if (SkinData.Equipped(kind) != index)
        {
            UIKit.Click();
            SkinData.Equip(kind, index);
        }

        RefreshAll();
    }

    // ---------- Test yardımcıları (Inspector'daki dişli menüsünden) ----------

    [ContextMenu("TEST: Add 200 coins")]
    private void TestAddCoins()
    {
        GameData.Coins += 200;
    }
}

