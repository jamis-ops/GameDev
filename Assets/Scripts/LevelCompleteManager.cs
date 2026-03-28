// Assets/Scripts/LevelCompleteManager.cs
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelCompleteManager : MonoBehaviour
{
    [Header("Current Level")]
    public int currentLevel = 1;

    [Header("Finish Scene Name")]
    public string finishSceneName = "FinishScene";

    /// <summary>
    /// Existing behavior: saves progress and then loads <see cref="finishSceneName"/>.
    /// </summary>
    public void CompleteLevel()
    {
        SaveCompletionProgress();

        if (!string.IsNullOrEmpty(finishSceneName))
        {
            SceneManager.LoadScene(finishSceneName);
        }
        else
        {
            Debug.LogWarning("[LevelCompleteManager] finishSceneName is empty; not loading a finish scene.");
        }
    }

    /// <summary>
    /// Saves progress without loading any scene.
    /// Useful when your level completion UI returns to the map from the level scene.
    /// </summary>
    public void SaveCompletionProgress()
    {
        if (currentLevel < 1)
        {
            Debug.LogError("[LevelCompleteManager] currentLevel is invalid: " + currentLevel + ". Clamping to 1.");
            currentLevel = 1;
        }

        int highestUnlockedLevelBefore = PlayerPrefs.GetInt(ProgressKeys.HighestUnlockedLevel, 1);

        // Save the level that was completed
        PlayerPrefs.SetInt(ProgressKeys.LastCompletedLevel, currentLevel);

        // Unlock the next level
        int nextLevelToUnlock = currentLevel + 1;

        // Only update if the next level is higher than current saved value
        if (nextLevelToUnlock > highestUnlockedLevelBefore)
        {
            PlayerPrefs.SetInt(ProgressKeys.HighestUnlockedLevel, nextLevelToUnlock);
        }

        PlayerPrefs.Save();

        int highestUnlockedLevelAfter = PlayerPrefs.GetInt(ProgressKeys.HighestUnlockedLevel, 1);
        int lastCompletedAfter = PlayerPrefs.GetInt(ProgressKeys.LastCompletedLevel, 1);

        Debug.Log("[LevelCompleteManager] SaveCompletionProgress()");
        Debug.Log("[LevelCompleteManager] currentLevel=" + currentLevel);
        Debug.Log("[LevelCompleteManager] highestUnlockedLevelBefore=" + highestUnlockedLevelBefore);
        Debug.Log("[LevelCompleteManager] nextLevelToUnlock=" + nextLevelToUnlock);
        Debug.Log("[LevelCompleteManager] highestUnlockedLevelAfter=" + highestUnlockedLevelAfter);
        Debug.Log("[LevelCompleteManager] lastCompletedLevelAfter=" + lastCompletedAfter);
    }
}