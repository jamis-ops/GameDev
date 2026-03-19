using UnityEngine;
using UnityEngine.SceneManagement;

public class MapLevelClick : MonoBehaviour
{
    [Header("Level Settings")]
    public int levelNumber = 1;
    public string sceneName = "Level1";

    private int highestUnlockedLevel;

    private void Start()
    {
        RefreshState();
    }

    public void RefreshState()
    {
        highestUnlockedLevel = PlayerPrefs.GetInt("HighestUnlockedLevel", 1);
    }

    private void OnMouseDown()
    {
        RefreshState();

        if (levelNumber <= highestUnlockedLevel)
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.Log("Level " + levelNumber + " is still locked.");
        }
    }
}