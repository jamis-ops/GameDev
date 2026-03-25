using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelCompleteManager : MonoBehaviour
{
    [Header("Current Level")]
    public int currentLevel = 1;

    [Header("Finish Scene Name")]
    public string finishSceneName = "FinishScene";

    private const string HighestUnlockedLevelKey = "HighestUnlockedLevel";
    private const string LastCompletedLevelKey = "LastCompletedLevel";

    public void CompleteLevel()
    {
        // Save the level that was completed
        PlayerPrefs.SetInt(LastCompletedLevelKey, currentLevel);

        // Read current highest unlocked level
        int highestUnlockedLevel = PlayerPrefs.GetInt(HighestUnlockedLevelKey, 1);

        // Unlock the next level
        int nextLevelToUnlock = currentLevel + 1;

        // Only update if the next level is higher than current saved value
        if (nextLevelToUnlock > highestUnlockedLevel)
        {
            PlayerPrefs.SetInt(HighestUnlockedLevelKey, nextLevelToUnlock);
        }

        PlayerPrefs.Save();

        Debug.Log("Completed Level: " + currentLevel);
        Debug.Log("New HighestUnlockedLevel: " + PlayerPrefs.GetInt(HighestUnlockedLevelKey));

        SceneManager.LoadScene(finishSceneName);
    }
}