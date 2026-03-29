using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MapLevelClick : MonoBehaviour
{
    [Header("Level Settings")]
    public int levelNumber = 1;
    public string sceneName = "Level1";

    [Header("Sound Settings")]
    public float clickDelay = 0.15f;

    private int highestUnlockedLevel;
    private bool isClicked = false;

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
        if (isClicked) return;

        RefreshState();

        if (levelNumber <= highestUnlockedLevel)
        {
            isClicked = true;

            Debug.Log("Clicked level " + levelNumber + " -> " + sceneName);

            if (UIButtonSoundManager.instance != null)
            {
                UIButtonSoundManager.instance.PlayClickSound();
            }
            else
            {
                Debug.LogWarning("MapLevelClick: UIButtonSoundManager instance not found in scene.");
            }

            StartCoroutine(LoadLevelAfterSound());
        }
        else
        {
            Debug.Log("Level " + levelNumber + " is still locked.");
        }
    }

    private IEnumerator LoadLevelAfterSound()
    {
        yield return new WaitForSeconds(clickDelay);
        SceneManager.LoadScene(sceneName);
    }
}