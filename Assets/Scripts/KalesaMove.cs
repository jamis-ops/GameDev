using UnityEngine;

public class KalesaMove : MonoBehaviour
{
    [Header("Movement Points")]
    public float pointA = 50f;   // first X position
    public float pointB = 70f;   // second X position

    [Header("Movement Speed")]
    public float speed = 2f;

    [Header("Flip Sprite")]
    public bool flipSprite = true;

    private bool movingRight = true;
    private float leftPoint;
    private float rightPoint;

    void Start()
    {
        // Makes sure the movement still works even if pointA and pointB are entered in reverse
        leftPoint = Mathf.Min(pointA, pointB);
        rightPoint = Mathf.Max(pointA, pointB);

        // Decide first movement direction based on current position
        if (transform.position.x >= rightPoint)
        {
            movingRight = false;
        }
        else if (transform.position.x <= leftPoint)
        {
            movingRight = true;
        }
    }

    void Update()
    {
        MoveKalesa();
    }

    void MoveKalesa()
    {
        Vector3 position = transform.position;

        if (movingRight)
        {
            position.x += speed * Time.deltaTime;

            if (position.x >= rightPoint)
            {
                position.x = rightPoint;
                movingRight = false;

                if (flipSprite)
                    Flip();
            }
        }
        else
        {
            position.x -= speed * Time.deltaTime;

            if (position.x <= leftPoint)
            {
                position.x = leftPoint;
                movingRight = true;

                if (flipSprite)
                    Flip();
            }
        }

        transform.position = position;
    }

    void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}