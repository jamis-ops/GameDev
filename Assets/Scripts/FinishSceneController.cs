using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishSceneController : MonoBehaviour
{
    [Header("Map Scene Name")]
    public string mapSceneName = "MapScene";

    public void GoToMap()
    {
        SceneManager.LoadScene(mapSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}