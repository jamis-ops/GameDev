using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Scene Names")]
    public string mapSceneName = "MapScene";

    [Header("Panels")]
    public GameObject storyPanel;
    public GameObject settingsPanel;

    private void Start()
    {
        // Make sure both panels are hidden when the menu starts
        if (storyPanel != null)
            storyPanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    public void StartGame()
    {
        Time.timeScale = 1f;

        if (MainMenuMusicManager.instance != null)
        {
            MainMenuMusicManager.instance.StopMusic();
        }

        SceneManager.LoadScene(mapSceneName);
    }

    public void OpenStory()
    {
        Debug.Log("OpenStory clicked");

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (storyPanel != null)
            storyPanel.SetActive(true);
        else
            Debug.LogError("StoryPanel is not assigned in MainMenuManager.");
    }

    public void CloseStory()
    {
        Debug.Log("CloseStory clicked");

        if (storyPanel != null)
            storyPanel.SetActive(false);
        else
            Debug.LogError("StoryPanel is not assigned in MainMenuManager.");
    }

    public void OpenSettings()
    {
        Debug.Log("OpenSettings clicked");

        if (storyPanel != null)
            storyPanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(true);
        else
            Debug.LogError("SettingsPanel is not assigned in MainMenuManager.");
    }

    public void CloseSettings()
    {
        Debug.Log("CloseSettings clicked");

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
        else
            Debug.LogError("SettingsPanel is not assigned in MainMenuManager.");
    }

    public void ResetProgress()
    {
        PlayerPrefs.SetInt("HighestUnlockedLevel", 1);
        PlayerPrefs.DeleteKey("LastCompletedLevel");
        PlayerPrefs.Save();

        Debug.Log("Progress has been reset.");
    }

    public void ExitGame()
    {
        Debug.Log("Game Closed");

        if (MainMenuMusicManager.instance != null)
        {
            MainMenuMusicManager.instance.StopMusic();
        }

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}