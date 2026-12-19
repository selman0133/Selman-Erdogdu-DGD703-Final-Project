using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class GameManager : MonoBehaviour
{
    private enum State { Playing, Won, Lost }

    [Header("Play Area")]
    [SerializeField] private RectTransform shapeLayer;
    [SerializeField] private RectTransform spawnArea;
    [SerializeField] private RectTransform zoneLeft;
    [SerializeField] private RectTransform zoneRight;
    [SerializeField] private RectTransform wand;
    [Tooltip("Değneğin ucunun itme yarıçapı.")]
    [SerializeField] private float tipRadius = 40f;
    [Tooltip("İtilen şeklin kaymaya devam etme oranı (0 = hemen durur, 1 = çok kayar).")]
    [SerializeField] [Range(0f, 1f)] private float pushInertia = 0.5f;
    [Tooltip("Kayan şeklin yavaşlama hızı. Büyük değer = çabuk durur.")]
    [SerializeField] private float shapeFriction = 6f;
    [Tooltip("Değneğin ortasından, şekle değen ucuna olan uzaklık. Üst uç: (-19, 59), alt uç: (13, -36).")]
    [SerializeField] private Vector2 wandTipOffset = new Vector2(-19f, 59f);

    [Header("HUD")]
    [SerializeField] private Image healthImage;
    [SerializeField] private Sprite[] healthSprites;
    [SerializeField] private Image[] hearts;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text movesText;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private string movesPrefix = "";

    [Header("Panels")]
    [SerializeField] private PopupPanel pausePanel;
    [SerializeField] private PopupPanel winPanel;
    [SerializeField] private PopupPanel losePanel;
    [SerializeField] private SettingsPanel settingsPanel;
    [SerializeField] private TMP_Text winCoinsText;
    [Tooltip("Boş bırakılırsa Window/TitleText otomatik bulunur.")]
    [SerializeField] private TMP_Text winTitleText;
    [Tooltip("Boş bırakılırsa Window/TitleText otomatik bulunur.")]
    [SerializeField] private TMP_Text loseTitleText;
    [SerializeField] private TMP_Text loseReasonText;

    private State state = State.Playing;
    private bool isPaused;
    private int level;
    private int lives = 3;
    private int movesLeft;
    private int sortedCount;
    private int totalShapes;
    private Quaternion wandBaseRotation;
    private Vector3 lastTip;
    private float wandAngle;
    private Rect playBounds;
    private readonly List<ShapeItem> shapes = new List<ShapeItem>();

    private readonly int[] owner = { -1, -1 };
    private readonly int[] slotCount = new int[2];
    private readonly Color[] shapeColors = new Color[2];
    private Image[] zoneImages;

    private static readonly Color ZoneEmpty = new Color(1f, 1f, 1f, 0.25f);

    public bool CanDrag
    {
        get { return state == State.Playing && !isPaused && !TutorialPanel.Open; }
    }

    private bool UsesHealthBar
    {
        get { return healthImage != null && healthSprites != null && healthSprites.Length >= 4; }
    }

    private void Start()
    {
        Time.timeScale = 1f;

        level = GameData.PlayLevel > 0 ? GameData.PlayLevel : GameData.CurrentLevel;
        level = Mathf.Clamp(level, 1, GameData.MaxLevel);

        SetTitle(winPanel, winTitleText, "Level " + level + " Completed");
        SetTitle(losePanel, loseTitleText, "Level " + level + " Failed");

        ResultPanelStyler.Apply(winPanel, true);
        ResultPanelStyler.Apply(losePanel, false);
        ButtonFX.InstallAll();

        zoneImages = new Image[] { zoneLeft.GetComponent<Image>(), zoneRight.GetComponent<Image>() };
        zoneImages[0].color = ZoneEmpty;
        zoneImages[1].color = ZoneEmpty;

        if (wand != null)
        {
            wandBaseRotation = wand.localRotation;

            Image wandImage = wand.GetComponent<Image>();
            if (wandImage != null)
            {
                wandImage.raycastTarget = false;
                if (SkinData.Equipped(SkinKind.Wand) > 0)
                {
                    wandImage.sprite = WandSkinSprites.Build(SkinData.EquippedWandTint, wand.sizeDelta, wandTipOffset);
                }
                wandImage.color = Color.white;
            }
        }

        CreateTouchArea();
        ComputeBounds();

        if (UsesHealthBar)
        {
            healthImage.preserveAspect = true;
            healthImage.sprite = healthSprites[3];
        }
        else if (hearts != null)
        {
            for (int i = 0; i < hearts.Length; i++)
            {
                hearts[i].sprite = ShapeSprites.Heart;
                hearts[i].preserveAspect = true;
                hearts[i].color = Color.white;
            }
        }

        BuildLevel();
        UpdateHud(false);
        RectTransform[] heartsRef = null;
        if (hearts != null && hearts.Length > 0 && hearts[0] != null)
        {
            heartsRef = new RectTransform[hearts.Length];
            for (int i = 0; i < hearts.Length; i++) heartsRef[i] = hearts[i] != null ? hearts[i].rectTransform : null;
        }
        else if (healthImage != null) heartsRef = new RectTransform[] { healthImage.rectTransform };
        LevelBadge.Build(heartsRef, level);

        // İlk oyunda kısa "How to Play" kartı
        TutorialPanel.ResetOpenState();
        if (TutorialPanel.ShouldShow)
        {
            Canvas rootCanvas = zoneLeft.GetComponentInParent<Canvas>();
            if (rootCanvas != null) rootCanvas = rootCanvas.rootCanvas;
            TMP_FontAsset font = levelText != null ? levelText.font : null;
            if (losePanel != null)
            {
                Transform loseTitle = losePanel.transform.Find("Window/TitleText");
                TMP_Text loseText = loseTitle != null ? loseTitle.GetComponent<TMP_Text>() : null;
                if (loseText != null) font = loseText.font;
            }
            if (rootCanvas != null) TutorialPanel.Show(rootCanvas.transform, font);
        }
    }

    private void Update()
    {
        StepShapes(Time.deltaTime);

        if (EscapePressed() && state == State.Playing)
        {
            if (isPaused)
            {
                if (settingsPanel != null) settingsPanel.Close();
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    // Win ve Lose başlıkları oynanan level'e göre yazılır.
    private void SetTitle(PopupPanel panel, TMP_Text field, string text)
    {
        TMP_Text title = field;

        if (title == null && panel != null)
        {
            Transform found = panel.transform.Find("Window/TitleText");
            if (found != null) title = found.GetComponent<TMP_Text>();
        }

        if (title != null) title.text = text;
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    private bool EscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(KeyCode.Escape);
#else
        return false;
#endif
    }

    // ---------- Level kurulumu ----------

    private void GetLevelSetup(int lvl, out bool triangles, out Color colorA, out Color colorB, out int countA, out int countB, out int moves)
    {
        switch (lvl)
        {
            case 2:
                triangles = false;
                colorA = Hex("3FA7FF");
                colorB = Hex("FFD93D");
                countA = 10;
                countB = 10;
                moves = 23;
                break;
            case 3:
                triangles = false;
                colorA = Hex("FF9F43");
                colorB = Hex("A66CFF");
                countA = 15;
                countB = 15;
                moves = 33;
                break;
            default:
                triangles = true;
                colorA = Hex("3DDC4F");
                colorB = Hex("FF7EB6");
                countA = 10;
                countB = 10;
                moves = 25;
                break;
        }
    }

    private static Color Hex(string hex)
    {
        Color color;
        if (ColorUtility.TryParseHtmlString("#" + hex, out color)) return color;
        return Color.white;
    }

    private void BuildLevel()
    {
        bool triangles;
        Color colorA, colorB;
        int countA, countB, moves;
        GetLevelSetup(level, out triangles, out colorA, out colorB, out countA, out countB, out moves);

        shapeColors[0] = colorA;
        shapeColors[1] = colorB;
        movesLeft = moves;
        totalShapes = countA + countB;
        sortedCount = 0;

        List<int> order = new List<int>();
        for (int i = 0; i < countA; i++) order.Add(0);
        for (int i = 0; i < countB; i++) order.Add(1);

        for (int i = order.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = order[i];
            order[i] = order[j];
            order[j] = temp;
        }

        Sprite sprite = triangles ? ShapeSprites.Triangle : ShapeSprites.Circle;
        sprite = SkinData.ShapeSprite(sprite);

        const int cols = 3;
        int rows = Mathf.CeilToInt(order.Count / (float)cols);
        Rect area = spawnArea.rect;
        float stepX = area.width / cols;
        float stepY = area.height / rows;
        float size = Mathf.Min(Mathf.Min(stepX, stepY) * 0.92f, 100f);

        for (int k = 0; k < order.Count; k++)
        {
            int col = k % cols;
            int row = k / cols;
            float x = area.xMin + stepX * (col + 0.5f) + Random.Range(-5f, 5f);
            float y = area.yMax - stepY * (row + 0.5f) + Random.Range(-5f, 5f);

            Vector3 home = shapeLayer.InverseTransformPoint(spawnArea.TransformPoint(new Vector3(x, y, 0f)));
            home.z = 0f;

            CreateShape(k, order[k], sprite, shapeColors[order[k]], size, home);
        }
    }

    private void CreateShape(int index, int colorIndex, Sprite sprite, Color color, float size, Vector3 home)
    {
        GameObject go = new GameObject("Shape_" + index, typeof(RectTransform), typeof(Image), typeof(ShapeItem));
        go.transform.SetParent(shapeLayer, false);

        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(size, size);
        rt.localPosition = home;

        Image image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = false;

        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0.12f, 0.23f, 0.42f, 1f);
        outline.effectDistance = new Vector2(3f, -3f);

        ShapeItem item = go.GetComponent<ShapeItem>();
        item.Setup(this, colorIndex, color, home, size * 0.45f);
        shapes.Add(item);

        go.transform.localScale = Vector3.zero;
        go.transform.DOScale(1f, 0.35f)
            .SetEase(Ease.OutBack)
            .SetDelay(index * 0.03f)
            .SetUpdate(true)
            .SetLink(go);
    }

    // ---------- Değnek ----------
    // Değnek parmağı (ya da fareyi) takip eder ve şekilleri iter. Bir şekil bölgeye girince
    // kontrol edilir: doğruysa yerleşir, yanlışsa can gider ve ortaya geri döner.

    // Masanın üstüne görünmez bir dokunma alanı koyar (ShapeLayer'ın ilk çocuğu).
    private void CreateTouchArea()
    {
        GameObject go = new GameObject("TouchArea", typeof(RectTransform), typeof(Image), typeof(WandInput));
        go.transform.SetParent(shapeLayer, false);
        go.transform.SetAsFirstSibling();

        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image img = go.GetComponent<Image>();
        img.color = new Color(0f, 0f, 0f, 0f);
        img.raycastTarget = true;

        go.GetComponent<WandInput>().Setup(this);
    }

    // Şekillerin hareket edebileceği alan: iki bölgenin birleşimi.
    private void ComputeBounds()
    {
        Vector3[] corners = new Vector3[4];
        float minX = float.MaxValue, minY = float.MaxValue;
        float maxX = float.MinValue, maxY = float.MinValue;

        RectTransform[] zones = { zoneLeft, zoneRight };
        for (int z = 0; z < zones.Length; z++)
        {
            zones[z].GetWorldCorners(corners);
            for (int k = 0; k < 4; k++)
            {
                Vector3 local = shapeLayer.InverseTransformPoint(corners[k]);
                minX = Mathf.Min(minX, local.x);
                maxX = Mathf.Max(maxX, local.x);
                minY = Mathf.Min(minY, local.y);
                maxY = Mathf.Max(maxY, local.y);
            }
        }

        playBounds = Rect.MinMaxRect(minX, minY, maxX, maxY);
    }

    private Vector3 ToLayerLocal(Vector2 screenPoint, Camera cam)
    {
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(shapeLayer, screenPoint, cam, out local);
        return new Vector3(local.x, local.y, 0f);
    }

    // Değneğin ucu verilen noktaya gelecek şekilde değneği yerleştirir.
    private void PlaceWand(Vector3 tip)
    {
        Vector3 offset = wand.localRotation * (Vector3)wandTipOffset;
        wand.localPosition = tip - offset;
    }

    public void WandDown(Vector2 screenPoint, Camera cam)
    {
        if (!CanDrag) return;

        Vector3 tip = ToLayerLocal(screenPoint, cam);
        lastTip = tip;

        if (wand != null)
        {
            DOTween.Kill(wand);
            wand.SetAsLastSibling();
            PlaceWand(tip);
        }

        PushShapes(tip, Vector2.zero);
    }

    public void WandMove(Vector2 screenPoint, Camera cam)
    {
        if (!CanDrag) return;

        Vector3 tip = ToLayerLocal(screenPoint, cam);
        float dt = Mathf.Max(Time.unscaledDeltaTime, 0.008f);
        Vector2 velocity = (Vector2)(tip - lastTip) / dt;

        if (wand != null)
        {
            // Hareket yönüne göre hafifçe sallanır.
            float target = Mathf.Clamp(-(tip.x - lastTip.x) * 0.6f, -18f, 18f);
            wandAngle = Mathf.Lerp(wandAngle, target, 0.25f);
            wand.localRotation = wandBaseRotation * Quaternion.Euler(0f, 0f, wandAngle);
            PlaceWand(tip);
        }

        // Hızlı harekette şekillerin içinden geçmemesi için yolu küçük adımlara böl.
        float distance = Vector3.Distance(lastTip, tip);
        int steps = Mathf.Clamp(Mathf.CeilToInt(distance / Mathf.Max(tipRadius * 0.6f, 1f)), 1, 12);
        for (int i = 1; i <= steps; i++)
        {
            PushShapes(Vector3.Lerp(lastTip, tip, i / (float)steps), velocity);
        }

        lastTip = tip;
    }

    // Parmak kalkınca değnek bulunduğu yerde kalır, sadece dik duruşa döner.
    public void WandUp(Vector2 screenPoint)
    {
        wandAngle = 0f;
        if (wand == null) return;

        DOTween.Kill(wand);
        wand.DOLocalRotateQuaternion(wandBaseRotation, 0.25f).SetUpdate(true).SetLink(wand.gameObject);
    }

    // Ucun değdiği şekilleri dışarı iter.
    private void PushShapes(Vector3 tip, Vector2 tipVelocity)
    {
        for (int i = 0; i < shapes.Count; i++)
        {
            ShapeItem s = shapes[i];
            if (s == null || !s.IsFree) continue;

            Vector2 offset = (Vector2)s.transform.localPosition - (Vector2)tip;
            float minDistance = tipRadius + s.Radius;
            float distance = offset.magnitude;
            if (distance >= minDistance) continue;

            Vector2 dir;
            if (distance > 0.001f) dir = offset / distance;
            else if (tipVelocity.sqrMagnitude > 0.01f) dir = tipVelocity.normalized;
            else dir = Vector2.up;

            s.transform.localPosition = new Vector3(tip.x + dir.x * minDistance, tip.y + dir.y * minDistance, 0f);

            float speed = Mathf.Min(tipVelocity.magnitude, 900f) * pushInertia;
            s.Velocity = dir * speed;
        }
    }

    // Her karede: kayma, yavaşlama, şekiller arası çarpışma, sınırlar, bölge kontrolü.
    private void StepShapes(float dt)
    {
        if (state != State.Playing || isPaused || dt <= 0f) return;

        float damp = Mathf.Exp(-shapeFriction * dt);

        for (int i = 0; i < shapes.Count; i++)
        {
            ShapeItem s = shapes[i];
            if (s == null || !s.IsFree) continue;

            Vector3 p = s.transform.localPosition;
            p += (Vector3)(s.Velocity * dt);
            s.Velocity *= damp;
            if (s.Velocity.sqrMagnitude < 4f) s.Velocity = Vector2.zero;
            s.transform.localPosition = p;
        }

        // Şekiller birbirinin içine girmesin, itilen şekil komşusunu da itsin.
        for (int i = 0; i < shapes.Count; i++)
        {
            ShapeItem a = shapes[i];
            if (a == null || !a.IsFree) continue;

            for (int j = i + 1; j < shapes.Count; j++)
            {
                ShapeItem b = shapes[j];
                if (b == null || !b.IsFree) continue;

                Vector2 pa = a.transform.localPosition;
                Vector2 pb = b.transform.localPosition;
                Vector2 d = pb - pa;
                float min = a.Radius + b.Radius;
                float dist = d.magnitude;
                if (dist >= min) continue;

                Vector2 n = dist > 0.001f ? d / dist : Vector2.right;
                float push = (min - dist) * 0.5f;
                pa -= n * push;
                pb += n * push;
                a.transform.localPosition = new Vector3(pa.x, pa.y, 0f);
                b.transform.localPosition = new Vector3(pb.x, pb.y, 0f);

                float va = Vector2.Dot(a.Velocity, n);
                float vb = Vector2.Dot(b.Velocity, n);
                if (va > vb)
                {
                    float exchange = (va - vb) * 0.5f * 0.8f;
                    a.Velocity -= n * exchange;
                    b.Velocity += n * exchange;
                }
            }
        }

        // Sınırlar ve bölge kontrolü.
        for (int i = 0; i < shapes.Count; i++)
        {
            if (state != State.Playing) break;

            ShapeItem s = shapes[i];
            if (s == null || !s.IsFree) continue;

            Vector3 p = s.transform.localPosition;
            float r = s.Radius;
            p.x = Mathf.Clamp(p.x, playBounds.xMin + r, playBounds.xMax - r);
            p.y = Mathf.Clamp(p.y, playBounds.yMin + r, playBounds.yMax - r);
            s.transform.localPosition = p;

            int side = -1;
            if (InZone(zoneLeft, p)) side = 0;
            else if (InZone(zoneRight, p)) side = 1;

            if (side >= 0) PlaceShape(s, side);
        }
    }

    private bool InZone(RectTransform zone, Vector3 layerLocal)
    {
        Vector3 local = zone.InverseTransformPoint(shapeLayer.TransformPoint(layerLocal));
        return zone.rect.Contains(local);
    }

    // ---------- Oynanış ----------

    private void PlaceShape(ShapeItem item, int side)
    {
        if (state != State.Playing)
        {
            item.ReturnHome();
            return;
        }

        movesLeft--;
        int colorIndex = item.ColorIndex;

        bool correct;
        if (owner[side] == -1)
        {
            // Boş bölgeyi sadece diğer tarafın sahibi olmayan renk alabilir.
            correct = owner[1 - side] != colorIndex;
        }
        else
        {
            correct = owner[side] == colorIndex;
        }

        if (correct)
        {
            if (owner[side] == -1)
            {
                owner[side] = colorIndex;
                ClaimZone(side, colorIndex);
            }

            item.LockAt(SlotPosition(side, slotCount[side]));
            slotCount[side]++;
            sortedCount++;
        }
        else
        {
            LoseLife();
            item.Reject();
        }

        UpdateHud(true);
        CheckEnd();
    }

    private Vector3 SlotPosition(int side, int index)
    {
        RectTransform zone = side == 0 ? zoneLeft : zoneRight;
        Rect r = zone.rect;
        int col = index % 3;
        int row = index / 3;

        // Bölge daralınca yerleşen şekiller sığsın diye sütun aralığı bölge genişliğine uyar.
        float spacing = Mathf.Clamp((r.width - 80f) / 2f, 60f, 88f);
        float x = r.center.x + (col - 1) * spacing;
        float y = r.yMax - 100f - row * 100f;

        Vector3 local = shapeLayer.InverseTransformPoint(zone.TransformPoint(new Vector3(x, y, 0f)));
        local.z = 0f;
        return local;
    }

    private void ClaimZone(int side, int colorIndex)
    {
        Color c = shapeColors[colorIndex];
        zoneImages[side].DOColor(new Color(c.r, c.g, c.b, 0.4f), 0.3f).SetUpdate(true).SetLink(zoneImages[side].gameObject);
    }

    private void LoseLife()
    {
        lives--;

        if (UsesHealthBar)
        {
            Transform target = healthImage.transform;
            healthImage.sprite = healthSprites[Mathf.Clamp(lives, 0, healthSprites.Length - 1)];

            DOTween.Kill(target, true);
            target.DOShakeScale(0.4f, 0.35f, 12).SetUpdate(true).SetLink(target.gameObject);
            return;
        }

        if (hearts == null || hearts.Length == 0) return;

        int index = Mathf.Clamp(lives, 0, hearts.Length - 1);
        Image heart = hearts[index];

        DOTween.Kill(heart.transform);
        heart.transform.DOShakeScale(0.4f, 0.6f, 12)
            .SetUpdate(true)
            .SetLink(heart.gameObject)
            .OnComplete(() => heart.DOFade(0.25f, 0.2f).SetUpdate(true).SetLink(heart.gameObject));
    }

    private void UpdateHud(bool animate)
    {
        if (levelText != null) levelText.text = "LEVEL " + level;

        if (movesText != null)
        {
            string moves = movesPrefix + movesLeft;
            if (movesText.text != moves)
            {
                movesText.text = moves;
                if (animate) Pop(movesText.transform);
            }
            movesText.color = movesLeft <= 3 ? new Color(1f, 0.35f, 0.35f) : Color.white;
        }

        if (progressText != null)
        {
            string progress = "Sorted " + sortedCount + " / " + totalShapes;
            if (progressText.text != progress)
            {
                progressText.text = progress;
                if (animate) Pop(progressText.transform);
            }
        }
    }

    private void Pop(Transform target)
    {
        DOTween.Kill(target, true);
        target.DOPunchScale(Vector3.one * 0.25f, 0.25f, 8, 0.8f).SetUpdate(true).SetLink(target.gameObject);
    }

    private void CheckEnd()
    {
        if (sortedCount >= totalShapes)
        {
            Win();
        }
        else if (lives <= 0)
        {
            Lose("Out of lives");
        }
        else if (movesLeft <= 0)
        {
            Lose("Out of moves");
        }
    }

    private void Win()
    {
        state = State.Won;
        // Win ekranı tasarımında altın yığınının üstünde sabit "20" yazıyor, ödül de 20.
        int earned = 20;
        GameData.CompleteLevel(earned);

        if (winCoinsText != null) winCoinsText.text = "+0";

        DOVirtual.DelayedCall(0.7f, () =>
        {
            winPanel.Open();

            int shown = 0;
            DOTween.To(() => shown, v =>
            {
                shown = v;
                if (winCoinsText != null) winCoinsText.text = "+" + v;
            }, earned, 0.8f).SetDelay(0.3f).SetUpdate(true).SetLink(gameObject);
        }, true).SetLink(gameObject);
    }

    private void Lose(string reason)
    {
        state = State.Lost;
        if (loseReasonText != null) loseReasonText.text = reason;

        DOVirtual.DelayedCall(0.7f, () => losePanel.Open(), true).SetLink(gameObject);
    }

    // ---------- Butonlar (Inspector'dan bağlanır) ----------

    public void PauseGame()
    {
        if (state != State.Playing || isPaused) return;

        isPaused = true;
        Time.timeScale = 0f;
        pausePanel.Open();
    }

    public void ResumeGame()
    {
        if (!isPaused) return;

        isPaused = false;
        Time.timeScale = 1f;
        pausePanel.Close();
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        DOTween.KillAll();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Level Completed > Continue: ana menüye dönmeden direkt sıradaki leveli açar.
    public void NextLevel()
    {
        Time.timeScale = 1f;
        DOTween.KillAll();
        // Coin zaten eklendi; menüde uçuş animasyonu beklemesin.
        GameData.PendingCoinGain = 0;
        GameData.PendingCoinStart = 0;
        GameData.PlayLevel = GameData.CurrentLevel;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        // Sahne değişmeden önce çalışan animasyonları durdur (yok olan objelere erişim hatasını önler).
        DOTween.KillAll();
        SceneManager.LoadScene("MainMenu");
    }
}

