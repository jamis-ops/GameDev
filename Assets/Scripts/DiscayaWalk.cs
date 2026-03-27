using UnityEngine;

public class DiscayaWalk : MonoBehaviour
{
    public static bool isFinished = false; // 🔥 ADD THIS

    [Header("Movement Settings")]
    public float walkSpeed = 5f;
    public float runSpeed = 10f;
    public float jumpForce = 7f;

    [Header("Ground Detection")]
    public Transform groundCheck;
    public float checkRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Sound Effects")]
    public AudioSource audioSource;
    public AudioClip jumpSound;

    [Header("Death Settings")]
    public float fallThreshold = -10f;

    private Rigidbody2D rb;
    private Animator anim;
    private float horizontalInput;
    private bool isGrounded;
    private bool isRunning;
    private bool isDead = false; // Prevents multiple game over calls

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        rb.freezeRotation = true;

        isFinished = false; // 🔥 RESET EVERY LEVEL
    }

    void Update()
    {
        // 🔥 STOP PLAYER WHEN FINISHED
        if (isFinished || isDead)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }

        // --- DEATH CHECK: FALLING ---
        if (transform.position.y < fallThreshold)
        {
            PlayerDies();
        }

        horizontalInput = Input.GetAxisRaw("Horizontal");

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);

        isRunning = Input.GetKey(KeyCode.LeftShift);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            if (audioSource != null && jumpSound != null)
            {
                audioSource.PlayOneShot(jumpSound);

            }
        }

        if (horizontalInput > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (horizontalInput < 0)
            transform.localScale = new Vector3(-1, 1, 1);

        if (anim != null)
        {
            anim.SetFloat("Speed", Mathf.Abs(horizontalInput));
            anim.SetBool("IsJumping", !isGrounded);
            anim.SetBool("IsRunning", isRunning && horizontalInput != 0);
        }
    }

    void FixedUpdate()
    {
        // 🔥 STOP MOVEMENT WHEN FINISHED
        if (isFinished) return;

        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        rb.linearVelocity = new Vector2(horizontalInput * currentSpeed, rb.linearVelocity.y);
    }

    // --- DEATH CHECK: COLLISION ---
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle") || collision.gameObject.CompareTag("Enemy"))
        {
            PlayerDies();
        }
    }

    void PlayerDies()
    {
        if (isDead) return;
        isDead = true;

        GameOverManager manager = FindObjectOfType<GameOverManager>();
        if (manager != null)
        {
            manager.TriggerGameOver();
        }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
    }
}