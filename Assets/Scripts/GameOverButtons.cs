using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverButtons : MonoBehaviour
{
    [Header("Scene Names")]
    public string mapSceneName = "MapScene";
    public string level1SceneName = "Level1";
    public string level2SceneName = "Level2";
    public string level3SceneName = "Level3";

    [Header("Total Number of Levels")]
    public int maxLevel = 3;

    public void TryAgain()
    {
        Time.timeScale = 1f;

        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.ResetTimer();
        }

        int completedLevel = PlayerPrefs.GetInt("LastCompletedLevel", 1);

        if (completedLevel == 1)
        {
            LoadSceneIfExists(level1SceneName);
        }
        else if (completedLevel == 2)
        {
            LoadSceneIfExists(level2SceneName);
        }
        else if (completedLevel == 3)
        {
            LoadSceneIfExists(level3SceneName);
        }
        else
        {
            Debug.LogError("GameOverButtons: Invalid LastCompletedLevel value: " + completedLevel);
            LoadSceneIfExists(level1SceneName);
        }
    }

    public void GiveUp()
    {
        Debug.Log("Player Gave Up");
        Application.Quit();
    }

    // Unlock the next level, then return to the map
    public void NextLevel()
    {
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