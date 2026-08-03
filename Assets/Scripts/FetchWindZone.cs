using UnityEngine;

public sealed class FetchWindZone : MonoBehaviour
{
    // Positive Y pushes upward, positive X pushes to the right.
    [SerializeField] private Vector2 windForce = new Vector2(0f, 14f);

    private void Awake()
    {
        // Wind zones should overlap the ball and apply force instead of blocking its path.
        if (!TryGetComponent(out Collider2D windCollider))
        {
            windCollider = gameObject.AddComponent<BoxCollider2D>();
        }

        windCollider.isTrigger = true;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        // AddForce runs every physics step while the ball remains inside the trigger.
        if (other.TryGetComponent(out Rigidbody2D ballBody))
        {
            ballBody.AddForce(windForce, ForceMode2D.Force);
        }
    }
}
