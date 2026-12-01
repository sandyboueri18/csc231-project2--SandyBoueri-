
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    [Header("Movement Settings")]
    public Vector2 movementOffset = new Vector2(6f, 0f);
    public float speed = 2f;

    private Vector2 startPosition;
    private Vector2 endPosition;
    private Vector2 targetPosition;

    private Rigidbody2D rb;
    public Vector2 PlatformVelocity { get; private set; }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        startPosition = rb.position;
        endPosition = startPosition + movementOffset;

        targetPosition = endPosition;
    }

    private void FixedUpdate()
    {
        Vector2 newPosition = Vector2.MoveTowards(
            rb.position,
            targetPosition,
            speed * Time.fixedDeltaTime
        );

        PlatformVelocity =
            (newPosition - rb.position) / Time.fixedDeltaTime;

        rb.MovePosition(newPosition);

        if (Vector2.Distance(newPosition, targetPosition) < 0.01f)
        {
            if (targetPosition == endPosition)
            {
                targetPosition = startPosition;
            }
            else
            {
                targetPosition = endPosition;
            }
        }
    }
}
