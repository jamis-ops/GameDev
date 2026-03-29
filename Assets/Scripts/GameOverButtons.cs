using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverButtons : MonoBehaviour
{
    [Header("Scene Names")]
    public string mapSceneName = "MapScene";
    public string mainMenuSceneName = "MainMenu"; // ✅ ADD THIS
    public string level1SceneName = "Level1";
    public string level2SceneName = "Level2";
    public string level3SceneName = "Level3";

    [Header("Total Number of Levels")]
    public int maxLevel = 3;

    // =========================
    // TRY AGAIN
    // =========================
    public void TryAgain()
    {
        PlayClick();

        Time.timeScale = 1f;

        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.ResetTimer();
        }

        string currentScene = SceneManager.GetActiveScene().name;
        LoadSceneIfExists(currentScene);
    }

    // =========================
    // GIVE UP (FIXED)
    // =========================
    public void GiveUp()
    {
        PlayClick();

        Time.timeScale = 1f;

        Debug.Log("Player Gave Up -> Go to Main Menu");

        LoadSceneIfExists(mainMenuSceneName); // ✅ FIX HERE
    }

    // =========================
    // NEXT LEVEL
    // =========================
    public void NextLevel()
    {
        PlayClick();

        Time.timeScale = 1f;

        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.ResetTimer();
        }

        int completedLevel = PlayerPrefs.GetInt("LastCompletedLevel", 1);
        int highestUnlockedLevel = PlayerPrefs.GetInt("HighestUnlockedLevel", 1);

        if (completedLevel >= highestUnlockedLevel && completedLevel < maxLevel)
        {
            PlayerPrefs.SetInt("HighestUnlockedLevel", completedLevel + 1);
            PlayerPrefs.Save();
        }

        LoadSceneIfExists(mapSceneName);
    }

    // =========================
    // CLICK SOUND
    // =========================
    private void PlayClick()
    {
        if (UIButtonSoundManager.instance != null)
        {
            UIButtonSoundManager.instance.PlayClickSound();
        }
        else
        {
            Debug.LogWarning("UIButtonSoundManager not found in scene.");
        }
    }

    // =========================
    // SAFE SCENE LOAD
    // =========================
    private void LoadSceneIfExists(string sceneName)
    {
        if (SceneExistsInBuild(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError("Scene '" + sceneName + "' is not added in Build Settings.");
        }
    }

    private bool SceneExistsInBuild(string sceneName)
    {
        int sceneCount = SceneManager.sceneCountInBuildSettings;

        for (int i = 0; i < sceneCount; i++)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
            string sceneFileName = System.IO.Path.GetFileNameWithoutExtension(scenePath);

            if (sceneFileName == sceneName)
            {
                return true;
            }
        }

        return false;
    }
}