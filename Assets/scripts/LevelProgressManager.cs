using UnityEngine;

public class LevelProgressManager : MonoBehaviour
{
    public static int GetUnlockedLevel()
    {
        return PlayerPrefs.GetInt("UnlockedLevel", 1);
    }

    public static void UnlockLevel(int level)
    {
        if (level > GetUnlockedLevel())
        {
            PlayerPrefs.SetInt("UnlockedLevel", level);
            PlayerPrefs.Save();
        }
    }

    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey("UnlockedLevel");
        PlayerPrefs.Save();
    }
}