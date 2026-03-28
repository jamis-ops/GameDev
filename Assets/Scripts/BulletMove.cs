using UnityEngine;

public class BulletMove : MonoBehaviour
{
    public float speed = 10f;
    public Vector2 direction = Vector2.left;
    public float lifeTime = 5f;

    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (rb == null)
        {
            Debug.LogError("[BulletMove] Rigidbody2D is missing on bullet.");
            return;
        }

        rb.linearVelocity = direction.normalized * speed;

        Destroy(gameObject, lifeTime);
    }
}