using System.Collections;
using UnityEngine;

public class BounceTentCeiling : MonoBehaviour
{
    [Header("Bounce Settings")]
    public float bounceForce = 14f;          // How strong the player is pushed downward
    public float minHitSpeed = 1f;           // Minimum upward speed needed to trigger bounce

    [Header("Tent Bounce Visual")]
    public bool animateTent = true;
    public float squashAmount = 0.15f;       // How much the tent squashes
    public float squashSpeed = 12f;

    private Vector3 originalScale;
    private bool isAnimating = false;

    private void Start()
    {
        originalScale = transform.localScale;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Only react to player
        if (!collision.gameObject.CompareTag("Player"))
            return;

        Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
        if (playerRb == null)
            return;

        // Check if player hit the ceiling from below
        foreach (ContactPoint2D contact in collision.contacts)
        {
            // If the collision normal points downward,
            // it means the player hit the underside of this object
            if (contact.normal.y < -0.5f)
            {
                // Make sure player was moving upward before bouncing
                if (playerRb.linearVelocity.y > minHitSpeed)
                {
                    BouncePlayer(playerRb);

                    if (animateTent && !isAnimating)
                    {
                        StartCoroutine(AnimateBounce());
                    }
                }

                break;
            }
        }
    }

    private void BouncePlayer(Rigidbody2D playerRb)
    {
        Vector2 velocity = playerRb.linearVelocity;

        // Force the player downward
        velocity.y = -bounceForce;

        playerRb.linearVelocity = velocity;
    }

    private IEnumerator AnimateBounce()
    {
        isAnimating = true;

        Vector3 squashedScale = new Vector3(
            originalScale.x + squashAmount,
            originalScale.y - squashAmount,
            originalScale.z
        );

        // Squash
        while (Vector3.Distance(transform.localScale, squashedScale) > 0.01f)
        {
            transform.localScale = Vector3.Lerp(
                transform.localScale,
                squashedScale,
                Time.deltaTime * squashSpeed
            );
            yield return null;
        }

        // Return to normal
        while (Vector3.Distance(transform.localScale, originalScale) > 0.01f)
        {
            transform.localScale = Vector3.Lerp(
                transform.localScale,
                originalScale,
                Time.deltaTime * squashSpeed
            );
            yield return null;
        }

        transform.localScale = originalScale;
        isAnimating = false;
    }
}