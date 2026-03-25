using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
    public LevelCompleteManager levelCompleteManager;
    private bool hasFinished = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasFinished) return;

        if (other.CompareTag("Player"))
        {
            hasFinished = true;

            if (levelCompleteManager != null)
            {
                levelCompleteManager.CompleteLevel();
            }
            else
            {
                Debug.LogError("LevelCompleteManager is not assigned in the Inspector.");
            }
        }
    }
}