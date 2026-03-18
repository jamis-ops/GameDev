using TMPro;
using UnityEngine;

public class FinishLevelUI : MonoBehaviour
{
    public TextMeshProUGUI scoreText; // Shows final score after finish

    void Start()
    {
        // Only update score when ScoreManager has finished the game
        if (ScoreManager.instance != null && scoreText != null)
        {
            scoreText.text = "Score: " + ScoreManager.instance.GetFinalScoreFormatted();
        }
    }
}