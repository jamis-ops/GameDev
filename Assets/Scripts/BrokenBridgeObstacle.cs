using UnityEngine;

public class BrokenBridgeObstacle : MonoBehaviour
{
    [Header("Reference to GameManager")]
    public GameManager gameManager;

    private bool triggered = false;

    private void Start()
    {
        // Auto-find GameManager if not assigned manually
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }

        if (gameManager == null)
        {
            Debug.LogError("[BrokenBridgeObstacle] No GameManager found in the scene.");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            triggered = true;
            TriggerGameOver();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (triggered) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            triggered = true;
            TriggerGameOver();
        }
    }

    private void TriggerGameOver()
    {
        if (gameManager != null)
        {
            Debug.Log("[BrokenBridgeObstacle] Player hit broken bridge. Triggering Game Over.");
            gameManager.GameOver();
        }
        else
        {
            Debug.LogError("[BrokenBridgeObstacle] GameManager is missing.");
        }
    }
}