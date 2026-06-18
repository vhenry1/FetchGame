using UnityEngine;

public sealed class FetchSolidSurface : MonoBehaviour
{
    // Gives placed level pieces collision plus simple bounce/friction tuning.
    [SerializeField] private float bounciness = 0.25f;
    [SerializeField] private float friction = 0.35f;

    private void Awake()
    {
        // Add a BoxCollider2D automatically when a sprite does not already have a collider.
        if (!TryGetComponent(out Collider2D surfaceCollider))
        {
            surfaceCollider = gameObject.AddComponent<BoxCollider2D>();
        }

        surfaceCollider.isTrigger = false;
        // Runtime material keeps each surface's physics settings local to this object.
        surfaceCollider.sharedMaterial = new PhysicsMaterial2D(name + " Surface")
        {
            bounciness = bounciness,
            friction = friction
        };
    }
}
