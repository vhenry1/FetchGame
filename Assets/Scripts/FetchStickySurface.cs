using UnityEngine;

public sealed class FetchStickySurface : MonoBehaviour
{
    // Lower values make the ball lose speed faster while touching this surface.
    [SerializeField] private float velocityMultiplier = 0.35f;

    private void Awake()
    {
        // The surface is solid, but its physics material removes bounce and adds friction.
        if (!TryGetComponent(out Collider2D surfaceCollider))
        {
            surfaceCollider = gameObject.AddComponent<BoxCollider2D>();
        }

        surfaceCollider.isTrigger = false;
        surfaceCollider.sharedMaterial = new PhysicsMaterial2D(name + " Sticky")
        {
            bounciness = 0f,
            friction = 1f
        };
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        // Slow both movement and spin while the ball remains on the sticky surface.
        if (collision.collider.TryGetComponent(out Rigidbody2D ballBody))
        {
            ballBody.linearVelocity *= velocityMultiplier;
            ballBody.angularVelocity *= velocityMultiplier;
        }
    }
}
