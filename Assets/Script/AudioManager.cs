using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("Audio Clips")]
    public AudioClip bgmClip;       // Isi dengan: BGM .mp3
    public AudioClip uiHoverClip;   // Isi dengan: UI Hover.mp3
    public AudioClip uiClickClip;   // Isi dengan: UI Click.mp3

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        if (bgmSource != null && bgmClip != null)
        {
            bgmSource.clip = bgmClip;
            bgmSource.loop = true;
            if (!bgmSource.isPlaying)
                bgmSource.Play();
        }
    }

    public void PlayUIHover()
    {
        if (sfxSource != null && uiHoverClip != null)
            sfxSource.PlayOneShot(uiHoverClip);
    }

    public void PlayUIClick()
    {
        if (sfxSource != null && uiClickClip != null)
            sfxSource.PlayOneShot(uiClickClip);
    }
}