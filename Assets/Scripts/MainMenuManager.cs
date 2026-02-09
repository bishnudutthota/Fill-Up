using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button closeSettingsButton;
    [SerializeField] private Button bgmMuteButton, sfxMuteButton;
    [SerializeField] private Slider bgmSlider, sfxSlider;
    [SerializeField] private GameObject bgmUnmuteIcon, bgmMuteIcon;
    [SerializeField] private GameObject sfxUnmuteIcon, sfxMuteIcon;

    private CanvasGroup mainMenuCanvasGroup;

    private void Start()
    {
        playButton.onClick.AddListener(() => { PlayButtonClick(); StartGame(); });
        bgmMuteButton.onClick.AddListener(() => { PlayButtonClick(); ToggleBgmMute(); });
        sfxMuteButton.onClick.AddListener(() => { PlayButtonClick(); ToggleSfxMute(); });

        settingsButton.onClick.AddListener(() => { PlayButtonClick(); OpenSettings(); });
        closeSettingsButton.onClick.AddListener(() => { PlayButtonClick(); CloseSettings(); });

        bgmSlider.onValueChanged.AddListener(SetBgmVolume);
        sfxSlider.onValueChanged.AddListener(SetSfxVolume);

        settingsPanel.SetActive(false);

        mainMenuCanvasGroup = mainMenuPanel.GetComponent<CanvasGroup>();
        if (mainMenuCanvasGroup == null)
        {
            mainMenuCanvasGroup = mainMenuPanel.AddComponent<CanvasGroup>();
        }

        LoadUIValues();
    }

    private void StartGame()
    {
        SceneManager.LoadScene("Level");
    }

    private void LoadUIValues()
    {
        bgmSlider.value = PlayerPrefs.GetFloat("BGM_Volume", 1f);
        sfxSlider.value = PlayerPrefs.GetFloat("SFX_Volume", 1f);

        UpdateBgmMuteIcon();
        UpdateSfxMuteIcon();
    }

    private void SetBgmVolume(float volume)
    {
        AudioManager.Instance.SetBgmVolume(volume);
    }

    private void SetSfxVolume(float volume)
    {
        AudioManager.Instance.SetSfxVolume(volume);
    }

    private void ToggleBgmMute()
    {
        AudioManager.Instance.ToggleBgmMute();
        UpdateBgmMuteIcon();
    }

    private void ToggleSfxMute()
    {
        AudioManager.Instance.ToggleSfxMute();
        UpdateSfxMuteIcon();
    }

    private void UpdateBgmMuteIcon()
    {
        bool isMuted = AudioManager.Instance.IsBgmMuted();
        bgmMuteIcon.SetActive(isMuted);
        bgmUnmuteIcon.SetActive(!isMuted);
    }

    private void UpdateSfxMuteIcon()
    {
        bool isMuted = AudioManager.Instance.IsSfxMuted();
        sfxMuteIcon.SetActive(isMuted);
        sfxUnmuteIcon.SetActive(!isMuted);
    }

    private void OpenSettings()
    {
        settingsPanel.SetActive(true);

        mainMenuCanvasGroup.interactable = false;
        mainMenuCanvasGroup.blocksRaycasts = false;
    }

    private void CloseSettings()
    {
        settingsPanel.SetActive(false);

        mainMenuCanvasGroup.interactable = true;
        mainMenuCanvasGroup.blocksRaycasts = true;
    }

    private void PlayButtonClick()
    {
        AudioManager.Instance.PlayButtonClickSound();
    }
}