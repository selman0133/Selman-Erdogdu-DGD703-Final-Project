using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioClip musicClip;
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip coinClip;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.5f;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 1f;

    [Header("Music start")]
    [SerializeField] private bool playMusicOnStart = true;
    [SerializeField] private float musicFadeInDuration = 1.5f;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private AudioSource coinSource;
    private bool musicStarted;
    private Coroutine fadeRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            enabled = false;
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = musicClip;
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = 0f;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.volume = sfxVolume;

        // Coin sesi ayrı kaynakta: her coinde pitch biraz yükselir, tık sesini etkilemez.
        coinSource = gameObject.AddComponent<AudioSource>();
        coinSource.playOnAwake = false;
        coinSource.volume = sfxVolume;
    }

    private void OnEnable()
    {
        GameSettings.Changed += ApplySettings;
    }

    private void OnDisable()
    {
        GameSettings.Changed -= ApplySettings;
    }

    private void Start()
    {
        if (playMusicOnStart)
        {
            StartMusic();
        }
    }

    // Called by the Splash screen when the loading bar is almost full
    public void StartMusic()
    {
        if (musicStarted)
        {
            return;
        }

        musicStarted = true;
        ApplySettings();
    }

    public void PlayClick()
    {
        if (GameSettings.SoundOn && clickClip != null)
        {
            sfxSource.PlayOneShot(clickClip);
        }
    }

    // Coin göstergesine her coin vardığında çalar. pitch 1 = normal, yükseldikçe tizleşir.
    public void PlayCoin(float pitch = 1f)
    {
        if (GameSettings.SoundOn && coinClip != null)
        {
            coinSource.pitch = pitch;
            coinSource.PlayOneShot(coinClip);
        }
    }

    private void ApplySettings()
    {
        if (!musicStarted)
        {
            return;
        }

        if (GameSettings.MusicOn)
        {
            if (musicClip != null && !musicSource.isPlaying)
            {
                musicSource.volume = 0f;
                musicSource.Play();
                FadeMusicTo(musicVolume, musicFadeInDuration);
            }
        }
        else
        {
            if (fadeRoutine != null)
            {
                StopCoroutine(fadeRoutine);
                fadeRoutine = null;
            }

            musicSource.Stop();
        }
    }

    private void FadeMusicTo(float target, float duration)
    {
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }

        fadeRoutine = StartCoroutine(FadeRoutine(target, duration));
    }

    private IEnumerator FadeRoutine(float target, float duration)
    {
        float safeDuration = Mathf.Max(0.01f, duration);
        float start = musicSource.volume;
        float time = 0f;

        while (time < safeDuration)
        {
            time += Time.unscaledDeltaTime;
            musicSource.volume = Mathf.Lerp(start, target, time / safeDuration);
            yield return null;
        }

        musicSource.volume = target;
        fadeRoutine = null;
    }
}