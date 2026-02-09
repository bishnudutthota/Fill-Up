using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private Button backButton;
    [SerializeField] private Level[] levels; 
    [SerializeField] private Button[] levelButtons; 
    [SerializeField] private GameObject[] lockIcons; 

    private void Awake()
    {
        backButton.onClick.AddListener(() => { 
            AudioManager.Instance.PlayButtonClickSound(); // Play sound
            BackToHome(); 
        });
    }

    private void BackToHome()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private void Start()
    {
        int unlockedLevels = PlayerPrefs.GetInt("UnlockedLevels", 1); 

        for (int i = 0; i < levels.Length; i++)
        {
            if (i < unlockedLevels)
            {
                levelButtons[i].interactable = true;
                lockIcons[i].SetActive(false);
            }
            else
            {
                levelButtons[i].interactable = false;
                lockIcons[i].SetActive(true);
            }

            int levelIndex = i;
            levelButtons[i].onClick.AddListener(() => { 
                AudioManager.Instance.PlayButtonClickSound();
                LoadLevel(levelIndex); 
            });
        }
    }

    private void LoadLevel(int levelIndex)
    {
        if (levelIndex + 1 > PlayerPrefs.GetInt("UnlockedLevels", 1))
        {
            Debug.LogWarning("Level " + (levelIndex + 1) + " is locked!");
            return;
        }

        PlayerPrefs.SetInt("UnlockedLevels", levelIndex + 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Gameplay"); 
    }

    public static void UnlockNextLevel(int completedLevel)
    {
        int currentUnlocked = PlayerPrefs.GetInt("UnlockedLevels", 1);
        if (completedLevel + 1 > currentUnlocked)
        {
            PlayerPrefs.SetInt("UnlockedLevels", completedLevel + 1);
            PlayerPrefs.Save();
        }
    }


}
