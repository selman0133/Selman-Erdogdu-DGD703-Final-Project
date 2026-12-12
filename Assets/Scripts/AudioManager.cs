using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioClip musicClip;
    [SerializeField] private AudioClip clickClip;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.5f;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 1f;

    private AudioSource musicSource;
    private AudioSource sfxSource;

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
        musicSource.volume = musicVolume;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.volume = sfxVolume;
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
        ApplySettings();
    }

    public void PlayClick()
    {
        if (GameSettings.SoundOn && clickClip != null)
        {
            sfxSource.PlayOneShot(clickClip);
        }
    }

    private void ApplySettings()
    {
        if (GameSettings.MusicOn)
        {
            if (musicClip != null && !musicSource.isPlaying)
            {
                musicSource.Play();
            }
        }
        else
        {
            musicSource.Stop();
        }
    }
}