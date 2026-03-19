using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
    public LevelCompleteManager levelCompleteManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (levelCompleteManager != null)
            {
                levelCompleteManager.CompleteLevel();
            }
            else
            {
                Debug.LogError("FinishTrigger: LevelCompleteManager is not assigned in the Inspector.");
            }
        }
    }
}