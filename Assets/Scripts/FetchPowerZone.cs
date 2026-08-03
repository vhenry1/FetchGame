using System.Collections.Generic;
using UnityEngine;

public sealed class FetchPowerZone : MonoBehaviour
{
    // Power zones can boost speed and temporarily reduce gravity while the ball is inside.
    [SerializeField] private float velocityMultiplier = 1.35f;
    [SerializeField] private float gravityMultiplier = 0.65f;

    // Gravity is stored per ball so it can be restored when leaving the zone.
    private readonly Dictionary<Rigidbody2D, float> originalGravity = new Dictionary<Rigidbody2D, float>();

    private void Awake()
    {
        // Use a trigger collider so the zone affects motion without becoming a wall.
        if (!TryGetComponent(out Collider2D zoneCollider))
        {
            zoneCollider = gameObject.AddComponent<BoxCollider2D>();
        }

        zoneCollider.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out Rigidbody2D ballBody) || originalGravity.ContainsKey(ballBody))
        {
            return;
        }

        originalGravity[ballBody] = ballBody.gravityScale;
        // Apply the boost once on entry instead of every frame.
        ballBody.gravityScale *= gravityMultiplier;
        ballBody.linearVelocity *= velocityMultiplier;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.TryGetComponent(out Rigidbody2D ballBody) || !originalGravity.TryGetValue(ballBody, out var gravity))
        {
            return;
        }

        // Restore the ball's previous gravity so the zone effect does not leak into the rest of the level.
        ballBody.gravityScale = gravity;
        originalGravity.Remove(ballBody);
    }
}
