using UnityEngine;
using UnityEngine.SceneManagement; // Required for restarting the level

public class GameOverManager : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip gameOverClip;

    [Header("UI Settings")]
    public GameObject gameOverPanel; 

    private bool isGameOver = false;

    public void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (audioSource != null && gameOverClip != null)
        {
            audioSource.PlayOneShot(gameOverClip);
        }

        // Optional: Un-comment the line below if you want the game to freeze
        // Time.timeScale = 0f; 
    }

    // --- NEW FUNCTIONS FOR YOUR BUTTONS ---

    public void RestartGame()
    {
        // Reset time scale in case you paused it
        Time.timeScale = 1f; 
        
        // Reloads the current active scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitToMainMenu()
    {
        // If you have a scene named "MainMenu", it goes there. 
        // Otherwise, it just closes the app (only works in builds)
        Application.Quit(); 
        Debug.Log("Game Quit!"); 
    }
}