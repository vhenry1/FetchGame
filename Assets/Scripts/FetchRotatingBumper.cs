using UnityEngine;

public sealed class FetchRotatingBumper : MonoBehaviour
{
    // Rotating bumpers act like pinball bumpers that spin and kick the ball away.
    [SerializeField] private float rotationSpeed = 180f;
    [SerializeField] private float impulse = 5f;

    private void Awake()
    {
        // Make the bumper solid and bouncy even when dropped into a scene as a simple sprite.
        if (!TryGetComponent(out Collider2D bumperCollider))
        {
            bumperCollider = gameObject.AddComponent<CircleCollider2D>();
        }

        bumperCollider.isTrigger = false;
        bumperCollider.sharedMaterial = new PhysicsMaterial2D(name + " Bumper")
        {
            bounciness = 1.1f,
            friction = 0f
        };
    }

    private void Update()
    {
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Add an extra push away from the bumper center when the ball hits it.
        if (!collision.collider.TryGetComponent(out Rigidbody2D ballBody))
        {
            return;
        }

        var direction = ((Vector2)ballBody.transform.position - (Vector2)transform.position).normalized;
        ballBody.AddForce(direction * impulse, ForceMode2D.Impulse);
    }
}
