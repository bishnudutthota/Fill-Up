using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField] private AudioClip dragSound;

    private float bgmVolume = 1f;
    private float sfxVolume = 1f;
    private bool isBgmMuted = false;
    private bool isSfxMuted = false;

    private void Awake()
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

        LoadAudioSettings();
    }

    private void LoadAudioSettings()
    {
        // Load saved settings (if available)
        bgmVolume = PlayerPrefs.GetFloat("BGM_Volume", 1f);
        sfxVolume = PlayerPrefs.GetFloat("SFX_Volume", 1f);
        isBgmMuted = PlayerPrefs.GetInt("BGM_Muted", 0) == 1;
        isSfxMuted = PlayerPrefs.GetInt("SFX_Muted", 0) == 1;

        ApplyAudioSettings();

        if (!bgmSource.isPlaying)  
        {
            bgmSource.Play();
        }
    }

    private void ApplyAudioSettings()
    {
        bgmSource.volume = isBgmMuted ? 0 : bgmVolume;
        sfxSource.volume = isSfxMuted ? 0 : sfxVolume;
    }

    public void SetBgmVolume(float volume)
    {
        bgmVolume = volume;
        PlayerPrefs.SetFloat("BGM_Volume", volume);
        ApplyAudioSettings();
    }

    public void SetSfxVolume(float volume)
    {
        sfxVolume = volume;
        PlayerPrefs.SetFloat("SFX_Volume", volume);
        ApplyAudioSettings();
    }

    public void ToggleBgmMute()
    {
        isBgmMuted = !isBgmMuted;
        PlayerPrefs.SetInt("BGM_Muted", isBgmMuted ? 1 : 0);
        ApplyAudioSettings();
    }

    public void ToggleSfxMute()
    {
        isSfxMuted = !isSfxMuted;
        PlayerPrefs.SetInt("SFX_Muted", isSfxMuted ? 1 : 0);
        ApplyAudioSettings();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (!isSfxMuted)
        {
            sfxSource.PlayOneShot(clip, sfxVolume);
        }
    }

     public void PlayButtonClickSound()
    {
        PlaySFX(buttonClickSound);
    }

    public void PlayDragSound()
    {
        if (!isSfxMuted && dragSound != null && !sfxSource.isPlaying)
        {
            sfxSource.PlayOneShot(dragSound, sfxVolume);
        }
    }

    public bool IsBgmMuted() => isBgmMuted;
    public bool IsSfxMuted() => isSfxMuted;
}
