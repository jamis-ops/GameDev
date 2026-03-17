using TMPro;
using UnityEngine;

public class FinishLevelUI : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI scoreText; // Drag TMP Text in FinishLevel scene here

    void Start()
    {
        // Safety: Level scene pauses timeScale before loading
        Time.timeScale = 1f;

        if (ScoreManager.instance != null && scoreText != null)
        {
            // Show final timer
            scoreText.text = "Time: " + ScoreManager.instance.GetFormattedTime();
        }
        else if (scoreText == null)
        {
            Debug.LogWarning("ScoreText is not assigned in FinishLevelUI!");
        }
    }
}