using UnityEngine;
using System.Collections;

public class EnemyChase : MonoBehaviour
{
    public static bool gameFinished = false; // 🔥 ADD THIS

    public Transform player;

    [Header("Movement")]
    public float speed = 3f;
    public float jumpForce = 16f;

    [Header("Obstacle Detection")]
    public float obstacleDetectDistance = 2f;
    public LayerMask obstacleLayer;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.35f;
    public LayerMask groundLayer;

    [Header("Game Over UI")]
    public GameObject gameOverImage;

    private Rigidbody2D rb;
    private bool isGrounded;
    private bool gameEnded = false;
    private RectTransform gameOverRect;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        gameFinished = false; // 🔥 RESET

        if (gameOverImage != null)
        {
            gameOverRect = gameOverImage.GetComponent<RectTransform>();
        }
    }

    void FixedUpdate()
    {
        // 🔥 STOP ENEMY WHEN FINISHED
        if (player == null || gameEnded || gameFinished) return;

        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        float directionX = Mathf.Sign(player.position.x - transform.position.x);

        rb.linearVelocity = new Vector2(directionX * speed, rb.linearVelocity.y);

        transform.localScale = new Vector3(directionX, 1, 1);

        Vector2 lowRayOrigin = new Vector2(
            transform.position.x + directionX * 0.5f,
            transform.position.y - 0.2f
        );

        RaycastHit2D lowHit = Physics2D.Raycast(
            lowRayOrigin,
            Vector2.right * directionX,
            obstacleDetectDistance,
            obstacleLayer
        );

        Vector2 highRayOrigin = new Vector2(
            transform.position.x + directionX * 0.5f,
            transform.position.y + 0.2f
        );

        RaycastHit2D highHit = Physics2D.Raycast(
            highRayOrigin,
            Vector2.right * directionX,
            obstacleDetectDistance,
            obstacleLayer
        );

        if ((lowHit.collider != null || highHit.collider != null) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // 🔥 PREVENT GAME OVER AFTER FINISH
        if (collision.gameObject.CompareTag("Player") && !gameEnded && !gameFinished)
        {
            gameEnded = true;

            if (GameAudioManager.instance != null)
            {
                GameAudioManager.instance.StopMusic();
            }

            if (gameOverImage != null)
            {
                gameOverImage.SetActive(true);
                StartCoroutine(GameOverDropAnimation());
            }
        }
    }

    IEnumerator GameOverDropAnimation()
    {
        Time.timeScale = 0f;

        Vector2 startPos = new Vector2(0, 1200);
        Vector2 endPos = new Vector2(0, 0);

        float duration = 2f;
        float elapsed = 0f;

        gameOverRect.anchoredPosition = startPos;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration;
            t = 1f - Mathf.Pow(1f - t, 3f);

            gameOverRect.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
            yield return null;
        }

        gameOverRect.anchoredPosition = endPos;
    }

    void OnDrawGizmosSelected()
    {
        if (player == null) return;

        float directionX = Mathf.Sign(player.position.x - transform.position.x);

        Vector3 lowRay = new Vector3(
            transform.position.x + directionX * 0.5f,
            transform.position.y - 0.8f,
            0
        );

        Vector3 highRay = new Vector3(
            transform.position.x + directionX * 0.5f,
            transform.position.y + 0.2f,
            0
        );

        Gizmos.color = Color.red;
        Gizmos.DrawLine(lowRay, lowRay + Vector3.right * directionX * obstacleDetectDistance);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(highRay, highRay + Vector3.right * directionX * obstacleDetectDistance);
    }
}