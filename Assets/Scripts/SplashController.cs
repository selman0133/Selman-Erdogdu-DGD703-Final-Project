using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class SplashController : MonoBehaviour
{
    [Header("Logo")]
    [SerializeField] private RectTransform logo;
    [SerializeField] private CanvasGroup logoGroup;
    [SerializeField] private float logoDuration = 0.9f;

    [Header("Loading bar")]
    [SerializeField] private RectTransform loadingBar;
    [SerializeField] private Image loadingBarFill;
    [SerializeField] private float loadDuration = 3f;

    [Header("Music")]
    [SerializeField, Range(0.1f, 1f)] private float musicStartProgress = 0.85f;

    [Header("Fade out")]
    [SerializeField] private Image fadePanel;
    [SerializeField] private float fadeDuration = 0.6f;

    [Header("Next scene")]
    [SerializeField] private string nextScene = "MainMenu";

    private void Awake()
    {
        logoGroup.alpha = 0f;
        logo.localScale = Vector3.one * 0.6f;
        loadingBarFill.fillAmount = 0f;

        Color fadeColor = fadePanel.color;
        fadeColor.a = 0f;
        fadePanel.color = fadeColor;
    }

    private void Start()
    {
        Sequence sequence = DOTween.Sequence();
        sequence.SetLink(gameObject);

        // 1. The logo scales up and fades in
        sequence.Append(logoGroup.DOFade(1f, logoDuration));
        sequence.Join(logo.DOScale(Vector3.one, logoDuration).SetEase(Ease.OutBack));

        // 2. The loading bar fills from empty to full
        sequence.Append(loadingBarFill.DOFillAmount(1f, loadDuration).SetEase(Ease.InOutSine));

        // The music starts when the bar is almost full
        sequence.InsertCallback(logoDuration + loadDuration * musicStartProgress, StartMusic);

        // 3. "Done" reaction: the bar and the logo punch
        sequence.Append(loadingBar.DOPunchScale(Vector3.one * 0.15f, 0.4f, 6, 0.8f));
        sequence.Join(logo.DOPunchScale(Vector3.one * 0.1f, 0.4f, 6, 0.8f));

        // 4. The screen fades out and the Main Menu opens
        sequence.Append(fadePanel.DOFade(1f, fadeDuration));
        sequence.OnComplete(() => SceneManager.LoadScene(nextScene));
    }

    private void StartMusic()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StartMusic();
        }
    }
}