using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MainMenuButton : MonoBehaviour, IPointerClickHandler
{
    [Header("Main Menu Scene Name")]
    public string mainMenuSceneName = "MainMenu";

    [Header("Sound Settings")]
    public float clickDelay = 0.15f;

    private bool isClicked = false;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isClicked) return;

        isClicked = true;

        Debug.Log("Main Menu UI button clicked.");

        if (UIButtonSoundManager.instance != null)
        {
            UIButtonSoundManager.instance.PlayClickSound();
        }
        else
        {
            Debug.LogWarning("MainMenuButton: UIButtonSoundManager instance not found in scene.");
        }

        StartCoroutine(GoToMainMenuAfterSound());
    }

    private IEnumerator GoToMainMenuAfterSound()
    {
        yield return new WaitForSeconds(clickDelay);
        GoToMainMenu();
        isClicked = false;
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}