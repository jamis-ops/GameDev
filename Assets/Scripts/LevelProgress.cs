using UnityEngine;

public class LevelProgress : MonoBehaviour
{
    private void Awake()
    {
        if (!PlayerPrefs.HasKey("HighestUnlockedLevel"))
        {
            PlayerPrefs.SetInt("HighestUnlockedLevel", 1);
            PlayerPrefs.Save();
        }
    }

    public int GetHighestUnlockedLevel()
    {
        return PlayerPrefs.GetInt("HighestUnlockedLevel", 1);
    }

    public void ResetProgress()
    {
        PlayerPrefs.SetInt("HighestUnlockedLevel", 1);
        PlayerPrefs.DeleteKey("LastCompletedLevel");
        PlayerPrefs.Save();
    }
}