using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private TMP_Text levelButtonText;
    [SerializeField] private TMP_Text coinText;
    [SerializeField] private Sprite coinSprite;      // boşsa altın renkli daire çizilir
    [SerializeField] private int flyingCoins = 8;
    [SerializeField] private float coinSize = 70f;

    [Header("Exit button (opens under the settings gear)")]
    [SerializeField] private RectTransform exitButton;
    [SerializeField] private SettingsPanel settingsPanel;

    private CanvasGroup exitGroup;
    private Vector2 exitRestPosition;
    private bool exitShown;
    private bool settingsOpenedWhileShown;

    private void Awake()
    {
        if (exitButton != null)
        {
            exitGroup = exitButton.GetComponent<CanvasGroup>();
            if (exitGroup == null) exitGroup = exitButton.gameObject.AddComponent<CanvasGroup>();
            exitRestPosition = exitButton.anchoredPosition;
            exitButton.gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        GameData.ProgressReset += Refresh;
        GameData.CoinsChanged += OnCoinsChanged;
    }

    private void OnDisable()
    {
        GameData.ProgressReset -= Refresh;
        GameData.CoinsChanged -= OnCoinsChanged;
    }

    private void Start()
    {
        Time.timeScale = 1f;

        if (GameData.PendingCoinGain > 0 && coinText != null)
        {
            // Arayüz yerleşimi (Canvas / kamera) oturduktan sonra başlasın ki hedef konum doğru okunsun.
            coinText.text = GameData.PendingCoinStart.ToString();
            StartCoroutine(PlayCoinRewardNextFrame());
        }
        else
        {
            Refresh();
        }
    }

    private System.Collections.IEnumerator PlayCoinRewardNextFrame()
    {
        yield return null;
        yield return new WaitForEndOfFrame();
        Canvas.ForceUpdateCanvases();
        PlayCoinReward();
    }

    // Level kazanınca: coinler ekranın ortasından toplam coin göstergesine uçar.
    private void PlayCoinReward()
    {
        int gain = GameData.PendingCoinGain;
        int total = GameData.PendingCoinStart;
        GameData.PendingCoinGain = 0;
        GameData.PendingCoinStart = 0;

        if (levelButtonText != null) levelButtonText.text = "LEVEL " + GameData.CurrentLevel;
        coinText.text = total.ToString();

        Canvas canvas = coinText.canvas != null ? coinText.canvas.rootCanvas : null;
        if (canvas == null)
        {
            coinText.text = GameData.Coins.ToString();
            return;
        }

        int count = Mathf.Max(1, flyingCoins);
        int perCoin = Mathf.Max(1, gain / count);
        Vector3 start = canvas.transform.position;
        int reached = 0;

        for (int i = 0; i < count; i++)
        {
            GameObject go = new GameObject("FlyingCoin", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(canvas.transform, false);
            go.transform.SetAsLastSibling();

            RectTransform rt = (RectTransform)go.transform;
            rt.sizeDelta = Vector2.one * coinSize;
            rt.position = start + new Vector3(Random.Range(-120f, 120f), Random.Range(-60f, 120f), 0f) * canvas.transform.lossyScale.x;
            rt.localScale = Vector3.zero;

            Image img = go.GetComponent<Image>();
            img.raycastTarget = false;
            if (coinSprite != null)
            {
                img.sprite = coinSprite;
                img.preserveAspect = true;
            }
            else
            {
                img.sprite = ShapeSprites.Circle;
                img.color = new Color(1f, 0.76f, 0.1f, 1f);
            }

            float delay = 0.5f + i * 0.08f;
            Sequence seq = DOTween.Sequence().SetLink(go);
            seq.AppendInterval(delay);
            seq.Append(rt.DOScale(1f, 0.15f).SetEase(Ease.OutBack));
            // Hedef (sol üstteki toplam coin) uçuş başlarken güncel konumundan okunur.
            seq.AppendCallback(() =>
            {
                if (rt == null || coinText == null) return;
                rt.DOMove(coinText.transform.position, 0.55f).SetEase(Ease.InCubic).SetLink(go).OnComplete(() =>
                {
                reached++;
                if (AudioManager.Instance != null) AudioManager.Instance.PlayCoin(1f + reached * 0.06f);
                total += (reached == count) ? gain - perCoin * (count - 1) : perCoin;
                if (coinText != null)
                {
                    coinText.text = Mathf.Min(total, GameData.Coins).ToString();
                    coinText.transform.DOKill(true);
                    coinText.transform.DOPunchScale(Vector3.one * 0.2f, 0.25f, 6, 0.8f).SetLink(coinText.gameObject);
                }
                Destroy(go);
                });
            });
        }
    }

    // Mağazada alışveriş yapılınca coin yazısı hemen güncellenir.
    private void OnCoinsChanged()
    {
        if (coinText != null) coinText.text = GameData.Coins.ToString();
    }

    private void Refresh()
    {
        GameData.PendingCoinGain = 0;
        if (levelButtonText != null)
        {
            levelButtonText.text = "LEVEL " + GameData.CurrentLevel;
        }

        if (coinText != null)
        {
            coinText.text = GameData.Coins.ToString();
            coinText.transform.DOPunchScale(Vector3.one * 0.25f, 0.4f, 8, 0.8f).SetLink(coinText.gameObject);
        }
    }

    // Ayar çarkına bağlanır: 1. basış Exit butonunu açar (sonra hep kalır), sonraki basışlar Settings'i açar.
    public void OnGearPressed()
    {
        if (exitButton == null)
        {
            if (settingsPanel != null) settingsPanel.Open();
            return;
        }

        if (!exitShown)
        {
            ShowExit();
            settingsOpenedWhileShown = false;
        }
        else if (!settingsOpenedWhileShown)
        {
            // Exit yerinde kalır, sadece Settings açılır.
            settingsOpenedWhileShown = true;
            if (settingsPanel != null) settingsPanel.Open();
        }
        else
        {
            // Settings'ten döndükten sonra çarka bir kez daha basınca Exit tekrar gizlenir.
            HideExit();
        }
    }

    private void HideExit()
    {
        exitShown = false;
        settingsOpenedWhileShown = false;
        exitButton.DOKill();
        exitGroup.DOKill();

        exitGroup.DOFade(0f, 0.2f).SetLink(exitButton.gameObject);
        exitButton.DOScale(0.5f, 0.25f).SetEase(Ease.InBack).SetLink(exitButton.gameObject);
        exitButton.DOAnchorPos(exitRestPosition + new Vector2(0f, 60f), 0.25f).SetEase(Ease.InBack).SetLink(exitButton.gameObject)
            .OnComplete(() =>
            {
                exitButton.gameObject.SetActive(false);
                exitButton.localScale = Vector3.one;
                exitButton.anchoredPosition = exitRestPosition;
            });
    }

    private void ShowExit()
    {
        exitShown = true;
        exitButton.DOKill();
        exitGroup.DOKill();

        exitButton.gameObject.SetActive(true);
        exitGroup.alpha = 0f;
        exitButton.localScale = Vector3.one * 0.5f;
        exitButton.anchoredPosition = exitRestPosition + new Vector2(0f, 60f);

        exitGroup.DOFade(1f, 0.25f).SetLink(exitButton.gameObject);
        exitButton.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetLink(exitButton.gameObject);
        exitButton.DOAnchorPos(exitRestPosition, 0.35f).SetEase(Ease.OutBack).SetLink(exitButton.gameObject);

    }

    public void OnLevelPressed()
    {
        GameData.PlayLevel = GameData.CurrentLevel;
        DOVirtual.DelayedCall(0.3f, () => SceneManager.LoadScene("Game"), true).SetLink(gameObject);
    }

    public void OnQuitPressed()
    {
        DOVirtual.DelayedCall(0.3f, QuitGame, true).SetLink(gameObject);
    }

    private void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}