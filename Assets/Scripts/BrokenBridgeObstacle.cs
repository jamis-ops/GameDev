using UnityEngine;

public class BrokenBridgeObstacle : MonoBehaviour
{
    public GameManager gameManager;
    private bool triggered = false;

    private void Start()
    {
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }

        if (gameManager == null)
        {
            Debug.LogError("[BrokenBridgeObstacle] No GameManager found in scene.");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;

        Debug.Log("[BrokenBridgeObstacle] Trigger entered by: " + other.name);

        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player"))
        {
            triggered = true;
            TriggerGameOver();
        }
    }

    private void TriggerGameOver()
    {
        if (gameManager != null)
        {
            Debug.Log("[BrokenBridgeObstacle] Player fell into broken bridge trigger. Game Over.");
            gameManager.GameOver();
        }
        else
        {
            Debug.LogError("[BrokenBridgeObstacle] GameManager is missing.");
        }
    }
}