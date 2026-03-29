using System.Collections;
using UnityEngine;

public class MenuButtonClick : MonoBehaviour
{
    public enum ButtonType
    {
        Escape,
        Story,
        Settings,
        Exit,
        StoryBack,
        SettingsBack,
        ResetProgress
    }

    [Header("Button Settings")]
    public ButtonType buttonType;
    public MainMenuManager mainMenuManager;

    [Header("Sound Settings")]
    [Tooltip("Small delay so the click sound can play before the action happens.")]
    public float clickDelay = 0.15f;

    private bool isClicked = false;

    private void OnMouseDown()
    {
        if (isClicked) return;

        if (mainMenuManager == null)
        {
            Debug.LogError("MenuButtonClick: MainMenuManager is not assigned on " + gameObject.name);
            return;
        }

        isClicked = true;

        Debug.Log("Clicked: " + gameObject.name + " | Type: " + buttonType);

        // Play button click sound first
        if (UIButtonSoundManager.instance != null)
        {
            UIButtonSoundManager.instance.PlayClickSound();
        }
        else
        {
            Debug.LogWarning("MenuButtonClick: UIButtonSoundManager instance not found in scene.");
        }

        StartCoroutine(HandleButtonClick());
    }

    private IEnumerator HandleButtonClick()
    {
        yield return new WaitForSeconds(clickDelay);

        switch (buttonType)
        {
            case ButtonType.Escape:
                mainMenuManager.StartGame();
                break;

            case ButtonType.Story:
                mainMenuManager.OpenStory();
                break;

            case ButtonType.Settings:
                mainMenuManager.OpenSettings();
                break;

            case ButtonType.Exit:
                mainMenuManager.ExitGame();
                break;

            case ButtonType.StoryBack:
                mainMenuManager.CloseStory();
                break;

            case ButtonType.SettingsBack:
                mainMenuManager.CloseSettings();
                break;

            case ButtonType.ResetProgress:
                mainMenuManager.ResetProgress();
                break;
        }

        isClicked = false;
    }
}