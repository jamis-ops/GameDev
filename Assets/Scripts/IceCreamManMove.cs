using UnityEngine;

public class IceCreamManMove : MonoBehaviour
{
    [Header("Movement Range")]
    public float pointA = 50f;
    public float pointB = 70f;

    [Header("Speed")]
    public float speed = 2f;

    [Header("Animation")]
    public Animator animator;

    [Header("Flip")]
    public bool flipSprite = true;

    private float leftPoint;
    private float rightPoint;
    private bool movingRight = true;

    void Start()
    {
        // Fix range automatically
        leftPoint = Mathf.Min(pointA, pointB);
        rightPoint = Mathf.Max(pointA, pointB);

        // Decide starting direction
        if (transform.position.x >= rightPoint)
        {
            movingRight = false;
        }
        else if (transform.position.x <= leftPoint)
        {
            movingRight = true;
        }

        UpdateAnimation(true);
    }

    void Update()
    {
        Move();
    }

    void Move()
    {
        Vector3 pos = transform.position;

        if (movingRight)
        {
            pos.x += speed * Time.deltaTime;

            if (pos.x >= rightPoint)
            {
                pos.x = rightPoint;
                movingRight = false;

                if (flipSprite)
                    Flip();

                UpdateAnimation(true);
            }
        }
        else
        {
            pos.x -= speed * Time.deltaTime;

            if (pos.x <= leftPoint)
            {
                pos.x = leftPoint;
                movingRight = true;

                if (flipSprite)
                    Flip();

                UpdateAnimation(true);
            }
        }

        transform.position = pos;
    }

    void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    void UpdateAnimation(bool isWalking)
    {
        if (animator != null)
        {
            animator.SetBool("isWalking", isWalking);
        }
    }
}