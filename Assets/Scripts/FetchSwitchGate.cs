using UnityEngine;

public sealed class FetchSwitchGate : MonoBehaviour
{
    // Closed gates block the ball; open gates disable their collider and fade visually.
    [SerializeField] private bool startsOpen = false;

    private Collider2D gateCollider;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        // Cache the collider and renderer so SetOpen can update both gameplay and visuals.
        gateCollider = GetComponent<Collider2D>();
        if (gateCollider == null)
        {
            gateCollider = gameObject.AddComponent<BoxCollider2D>();
        }

        spriteRenderer = GetComponent<SpriteRenderer>();
        SetOpen(startsOpen);
    }

    public void SetOpen(bool open)
    {
        // When open, the gate stops blocking the ball.
        if (gateCollider != null)
        {
            gateCollider.enabled = !open;
        }

        // Transparency gives designers and players a quick visual read of the gate state.
        if (spriteRenderer != null)
        {
            var color = spriteRenderer.color;
            color.a = open ? 0.25f : 1f;
            spriteRenderer.color = color;
        }
    }
}
