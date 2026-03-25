using UnityEngine;

public class LightningObstacle : MonoBehaviour
{
    [Header("Lightning Timing")]
    public float activeTime = 1f;
    public float inactiveTime = 2f;
    public bool startActive = true;

    [Header("Optional References")]
    public Collider2D lightningCollider;
    public SpriteRenderer lightningRenderer;
    public Animator lightningAnimator;

    [Header("Game Over")]
    public GameObject gameOverUI; // Assign your Game Over panel here in Inspector

    private bool isActive;
    private float timer;
    private bool hasTriggeredGameOver = false;

    void Start()
    {
        if (lightningCollider == null)
        {
            lightningCollider = GetComponent<Collider2D>();
        }

        if (lightningRenderer == null)
        {
            lightningRenderer = GetComponent<SpriteRenderer>();
        }

        isActive = startActive;
        timer = isActive ? activeTime : inactiveTime;

        ApplyLightningState();

        // Make sure Game Over UI is hidden at start
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false);
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            isActive = !isActive;
            timer = isActive ? activeTime : inactiveTime;
            ApplyLightningState();
        }
    }

    private void ApplyLightningState()
    {
        if (lightningCollider != null)
        {
            lightningCollider.enabled = isActive;
        }

        if (lightningRenderer != null)
        {
            lightningRenderer.enabled = isActive;
        }

        if (lightningAnimator != null)
        {
            lightningAnimator.enabled = isActive;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActive || hasTriggeredGameOver)
            return;

        if (other.CompareTag("Player"))
        {
            hasTriggeredGameOver = true;

            Debug.Log("Player hit by lightning!");

            if (ScoreManager.instance != null)
            {
                ScoreManager.instance.ResetTimer();
            }

            // Stop the game
            Time.timeScale = 0f;

            // Show Game Over UI if assigned
            if (gameOverUI != null)
            {
                gameOverUI.SetActive(true);
            }
            else
            {
                Debug.LogWarning("LightningObstacle: No Game Over UI assigned.");
            }
        }
    }
}