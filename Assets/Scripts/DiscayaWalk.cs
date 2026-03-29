using UnityEngine;

public class DiscayaWalk : MonoBehaviour
{
    public static bool isFinished = false; // 🔥 ADD THIS

    [Header("Movement Settings")]
    public float walkSpeed = 5f;
    public float runSpeed = 10f;
    public float jumpForce = 7f;

    [Header("Slime Slow Settings")]
    public float slimeWalkSpeed = 2f;
    public float slimeRunSpeed = 4f;

    [Header("Ground Detection")]
    public Transform groundCheck;
    public float checkRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Sound Effects")]
    public AudioSource audioSource;
    public AudioClip jumpSound;

    private Rigidbody2D rb;
    private Animator anim;
    private float horizontalInput;
    private bool isGrounded;
    private bool isRunning;
    private bool isSlowed = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        rb.freezeRotation = true;

        isFinished = false; // 🔥 RESET EVERY LEVEL

        // Optional auto-get AudioSource if not assigned
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    void Update()
    {
        // 🔥 STOP PLAYER WHEN FINISHED
        if (isFinished)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }

        horizontalInput = Input.GetAxisRaw("Horizontal");

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);

        isRunning = Input.GetKey(KeyCode.LeftShift);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            // 🔥 PLAY JUMP SOUND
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

        float currentWalkSpeed = isSlowed ? slimeWalkSpeed : walkSpeed;
        float currentRunSpeed = isSlowed ? slimeRunSpeed : runSpeed;
        float currentSpeed = isRunning ? currentRunSpeed : currentWalkSpeed;

        rb.linearVelocity = new Vector2(horizontalInput * currentSpeed, rb.linearVelocity.y);
    }

    public void ApplySlimeSlow()
    {
        isSlowed = true;
    }

    public void RemoveSlimeSlow()
    {
        isSlowed = false;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
    }
}