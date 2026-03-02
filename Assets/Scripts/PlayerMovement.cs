using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float maxSpeed = 5f;
    public float slowDownRadius = 2f;

    private Vector2 targetPosition;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        targetPosition = transform.position;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            targetPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }
    }

    void FixedUpdate()
    {
        MoveToTarget();
    }

    void MoveToTarget()
    {
        Vector2 currentPos = transform.position;
        Vector2 desiredVelocity = targetPosition - currentPos;
        float distance = desiredVelocity.magnitude;

        if (distance > 0.1f)
        {
            desiredVelocity = desiredVelocity.normalized * maxSpeed;

            if (distance < slowDownRadius)
            {
                desiredVelocity *= (distance / slowDownRadius);
            }

            Vector2 steering = desiredVelocity - rb.linearVelocity;

            rb.AddForce(steering);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    public void SetTarget(Vector2 newTarget)
    {
        targetPosition = newTarget;
    }
}