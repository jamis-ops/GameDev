using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelCompleteManager : MonoBehaviour
{
    [Header("Current Level")]
    public int currentLevel = 1;

    [Header("Finish Scene Name")]
    public string finishSceneName = "FinishScene";

    public void CompleteLevel()
    {
        // Save the level that was just completed
        PlayerPrefs.SetInt("LastCompletedLevel", currentLevel);
        PlayerPrefs.Save();

        SceneManager.LoadScene(finishSceneName);
    }
}