using UnityEngine;

public class BulletDeadlyObstacle : MonoBehaviour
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
            Debug.LogError("[BulletDeadlyObstacle] No GameManager found in scene.");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;

        Debug.Log("[BulletDeadlyObstacle] Trigger hit: " + other.name);

        if (other.CompareTag("Player"))
        {
            triggered = true;
            TriggerGameOver();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (triggered) return;

        Debug.Log("[BulletDeadlyObstacle] Collision hit: " + collision.gameObject.name);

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
            Debug.Log("[BulletDeadlyObstacle] Bullet hit player. Triggering Game Over.");
            gameManager.GameOver();
        }
        else
        {
            Debug.LogError("[BulletDeadlyObstacle] GameManager is missing.");
        }
    }
}