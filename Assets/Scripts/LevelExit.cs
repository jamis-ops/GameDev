using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class LevelExit : MonoBehaviour
{
    private AudioSource exitSound; // This is your "Finish Level" sound
    private bool hasPlayed = false;

    void Start()
    {
        exitSound = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !hasPlayed)
        {
            hasPlayed = true;

            // 1. KILL THE BACKGROUND MUSIC IMMEDIATELY
            // This calls the FadeOut you wrote in GameAudioManager
            if (GameAudioManager.instance != null)
            {
                GameAudioManager.instance.StopMusic();
            }

            // 2. PLAY THE FINISH LEVEL SOUND
            if (exitSound != null && exitSound.clip != null)
            {
                exitSound.Play();
                
                // 3. WAIT FOR THE FINISH SOUND TO END BEFORE MOVING TO LEVEL 2
                Invoke("LoadNextLevel", exitSound.clip.length);
            }
            else
            {
                LoadNextLevel();
            }
        }
    }

    void LoadNextLevel()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            // If no Level 2 is found in Build Settings, go to Menu
            SceneManager.LoadScene(0); 
        }
    }
}