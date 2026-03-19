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

    public ButtonType buttonType;
    public MainMenuManager mainMenuManager;

    private void OnMouseDown()
    {
        if (mainMenuManager == null)
        {
            Debug.LogError("MenuButtonClick: MainMenuManager is not assigned on " + gameObject.name);
            return;
        }

        Debug.Log("Clicked: " + gameObject.name + " | Type: " + buttonType);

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
    }
}