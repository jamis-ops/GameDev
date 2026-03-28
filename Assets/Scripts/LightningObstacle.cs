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
    public GameManager gameManager;

    private bool isActive;
    private float timer;
    private bool hasTriggeredGameOver = false;

    private void Start()
    {
        if (lightningCollider == null)
        {
            lightningCollider = GetComponent<Collider2D>();
        }

        if (lightningRenderer == null)
        {
            lightningRenderer = GetComponent<SpriteRenderer>();
        }

        if (lightningAnimator == null)
        {
            lightningAnimator = GetComponent<Animator>();
        }

        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }

        if (gameManager == null)
        {
            Debug.LogError("[LightningObstacle] No GameManager found in the scene.");
        }

        isActive = startActive;
        timer = isActive ? activeTime : inactiveTime;

        ApplyLightningState();
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (hasTriggeredGameOver)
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

            Debug.Log("[LightningObstacle] Player hit by lightning!");

            if (ScoreManager.instance != null)
            {
                ScoreManager.instance.ResetTimer();
            }

            if (gameManager != null)
            {
                gameManager.GameOver();
            }
            else
            {
                Debug.LogError("[LightningObstacle] GameManager is missing.");
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isActive || hasTriggeredGameOver)
            return;

        if (collision.gameObject.CompareTag("Player"))
        {
            hasTriggeredGameOver = true;

            Debug.Log("[LightningObstacle] Player collided with lightning!");

            if (ScoreManager.instance != null)
            {
                ScoreManager.instance.ResetTimer();
            }

            if (gameManager != null)
            {
                gameManager.GameOver();
            }
            else
            {
                Debug.LogError("[LightningObstacle] GameManager is missing.");
            }
        }
    }
}