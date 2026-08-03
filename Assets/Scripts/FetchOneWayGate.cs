using UnityEngine;

public sealed class FetchOneWayGate : MonoBehaviour
{
    // Balls moving with this direction can pass through; balls moving against it are bounced back.
    [SerializeField] private Vector2 allowedDirection = Vector2.right;
    [SerializeField] private float blockedBounce = 0.85f;

    private void Awake()
    {
        // The gate is a trigger so it can inspect velocity without physically stopping every pass.
        if (!TryGetComponent(out Collider2D gateCollider))
        {
            gateCollider = gameObject.AddComponent<BoxCollider2D>();
        }

        gateCollider.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out Rigidbody2D ballBody))
        {
            return;
        }

        var velocity = ballBody.linearVelocity;
        if (velocity.sqrMagnitude <= 0.01f)
        {
            return;
        }

        var direction = allowedDirection.normalized;
        // Positive dot product means the ball is moving in the allowed direction.
        if (Vector2.Dot(velocity.normalized, direction) >= 0f)
        {
            return;
        }

        // Reflect the velocity to make the blocked side feel like a soft wall.
        ballBody.linearVelocity = Vector2.Reflect(velocity, direction) * blockedBounce;
    }
}
