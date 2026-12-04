
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class FullGameMenuManager : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainMenuPanel;
    public GameObject levelSelectPanel;
    public GameObject settingsPanel;

    [Header("Level Buttons")]
    public Button[] levelButtons;

    [Header("Level Status Text")]
    public TMP_Text[] levelStatusTexts;

    private void Start()
    {
       // LevelProgressManager.ResetProgress();
        Time.timeScale = 1f;
        ShowMainMenu();
        UpdateLevelButtons();
    }

    public void PlayGame()
    {
        LoadLevel(1);
    }

    public void ShowLevelSelect()
    {
        mainMenuPanel.SetActive(false);
        levelSelectPanel.SetActive(true);
        settingsPanel.SetActive(false);

        UpdateLevelButtons();
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        levelSelectPanel.SetActive(false);
        settingsPanel.SetActive(false);
    }

    public void ShowSettings()
    {
        mainMenuPanel.SetActive(false);
        levelSelectPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void LoadLevel(int level)
    {
        if (level >= 1 && level <= 3 &&
            level <= LevelProgressManager.GetUnlockedLevel())
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Level" + level);
        }
    }

    public void UpdateLevelButtons()
    {
        int unlockedLevel = LevelProgressManager.GetUnlockedLevel();

        for (int i = 0; i < levelButtons.Length; i++)
        {
            bool isUnlocked = (i + 1 <= unlockedLevel);

            levelButtons[i].interactable = isUnlocked;

            levelStatusTexts[i].text =
                isUnlocked ? "UNLOCKED" : "LOCKED";

            levelStatusTexts[i].color =
                isUnlocked
                ? new Color32(143, 223, 135, 255)
                : new Color32(255, 119, 119, 255);

            TMP_Text buttonText =
                levelButtons[i].GetComponentInChildren<TMP_Text>(true);

            buttonText.text = isUnlocked ? "PLAY" : "LOCKED";

            buttonText.color =
                isUnlocked
                ? new Color32(239, 211, 93, 255)
                : Color.white;

            levelButtons[i].image.color =
                isUnlocked
                ? new Color32(54, 189, 57, 255)
                : new Color32(85, 85, 85, 255);
        }
    }
}
