using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverButtons : MonoBehaviour
{
    // Name of the next level scene
    public string nextSceneName = "Level2";

    // Retry current level
    public void TryAgain()
    {
        Time.timeScale = 1f;

        // ✅ RESET TIMER BEFORE RELOAD
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.ResetTimer();
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Quit the game
    public void GiveUp()
    {
        Debug.Log("Player Gave Up");
        Application.Quit();
    }

    // Load next level
    public void NextLevel()
    {
        Time.timeScale = 1f;

        // ✅ RESET TIMER BEFORE NEXT LEVEL
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.ResetTimer();
        }

        if (SceneExistsInBuild(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogError("Scene '" + nextSceneName + "' is not added in Build Profiles.");
        }
    }

    // Check if the scene exists in Build Profiles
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