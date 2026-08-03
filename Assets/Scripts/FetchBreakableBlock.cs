using UnityEngine;

public sealed class FetchBreakableBlock : MonoBehaviour
{
    // Breakable blocks disappear after enough hard ball impacts.
    [SerializeField] private int hitsToBreak = 1;
    [SerializeField] private float minimumBreakSpeed = 1.5f;

    private int hitsTaken;

    private void Awake()
    {
        // Make the object solid even if a collider was not added manually in the scene.
        if (!TryGetComponent(out Collider2D blockCollider))
        {
            blockCollider = gameObject.AddComponent<BoxCollider2D>();
        }

        blockCollider.isTrigger = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Only the thrown ball should count as a hit.
        if (!collision.collider.TryGetComponent(out Rigidbody2D ballBody))
        {
            return;
        }

        // Slow taps are ignored so blocks require a purposeful throw.
        if (ballBody.linearVelocity.magnitude < minimumBreakSpeed)
        {
            return;
        }

        hitsTaken++;
        if (hitsTaken >= hitsToBreak)
        {
            // Disabling instead of destroying keeps the object easy to reset when the scene restarts.
            gameObject.SetActive(false);
        }
    }
}
