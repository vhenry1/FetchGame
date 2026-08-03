using UnityEngine;

public sealed class FetchBouncePad : MonoBehaviour
{
    [SerializeField] private float bounciness = 1.35f;
    [SerializeField] private float friction = 0.05f;

    private void Awake()
    {
        // Bounce pads need a solid collider so the ball can hit and rebound from them.
        if (!TryGetComponent(out Collider2D bounceCollider))
        {
            bounceCollider = gameObject.AddComponent<BoxCollider2D>();
        }

        bounceCollider.isTrigger = false;
        bounceCollider.sharedMaterial = new PhysicsMaterial2D(name + " Bounce")
        {
            bounciness = bounciness,
            friction = friction
        };
    }
}
