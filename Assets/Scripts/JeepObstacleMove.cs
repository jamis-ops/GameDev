using UnityEngine;

public class JeepObstacleMove : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 10f;
    public bool moveLeft = true;

    [Header("Stop Position")]
    public float stopX = 0f;

    [Header("Loop Settings")]
    public float stopWaitTime = 1f;     // wait time when jeep reaches stop position
    public float returnWaitTime = 1f;   // wait time when jeep returns to start position

    private Rigidbody2D rb;

    private float startX;
    private bool goingToStop = true;
    private bool isWaiting = false;
    private float waitTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startX = transform.position.x; // save the original starting position
    }

    void Update()
    {
        if (isWaiting)
        {
            HandleWaiting();
            return;
        }

        if (goingToStop)
        {
            MoveToStop();
            CheckStopPoint();
        }
        else
        {
            ReturnToStart();
            CheckStartPoint();
        }
    }

    void MoveToStop()
    {
        float direction = moveLeft ? -1f : 1f;

        if (rb != null)
        {
            rb.linearVelocity = new Vector2(direction * moveSpeed, 0f);
        }
        else
        {
            transform.Translate(Vector2.right * direction * moveSpeed * Time.deltaTime);
        }
    }

    void ReturnToStart()
    {
        float direction = moveLeft ? 1f : -1f;

        if (rb != null)
        {
            rb.linearVelocity = new Vector2(direction * moveSpeed, 0f);
        }
        else
        {
            transform.Translate(Vector2.right * direction * moveSpeed * Time.deltaTime);
        }
    }

    void CheckStopPoint()
    {
        if (moveLeft && transform.position.x <= stopX)
        {
            transform.position = new Vector3(stopX, transform.position.y, transform.position.z);
            StopMovement();
            goingToStop = false;
            StartWaiting(stopWaitTime);
        }
        else if (!moveLeft && transform.position.x >= stopX)
        {
            transform.position = new Vector3(stopX, transform.position.y, transform.position.z);
            StopMovement();
            goingToStop = false;
            StartWaiting(stopWaitTime);
        }
    }

    void CheckStartPoint()
    {
        if (moveLeft && transform.position.x >= startX)
        {
            transform.position = new Vector3(startX, transform.position.y, transform.position.z);
            StopMovement();
            goingToStop = true;
            StartWaiting(returnWaitTime);
        }
        else if (!moveLeft && transform.position.x <= startX)
        {
            transform.position = new Vector3(startX, transform.position.y, transform.position.z);
            StopMovement();
            goingToStop = true;
            StartWaiting(returnWaitTime);
        }
    }

    void StopMovement()
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    void StartWaiting(float time)
    {
        isWaiting = true;
        waitTimer = time;
    }

    void HandleWaiting()
    {
        waitTimer -= Time.deltaTime;

        if (waitTimer <= 0f)
        {
            isWaiting = false;
        }
    }
}