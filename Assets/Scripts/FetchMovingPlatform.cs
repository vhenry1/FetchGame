using UnityEngine;

public sealed class FetchMovingPlatform : MonoBehaviour
{
    // The platform moves from its starting point to startPosition + moveOffset and back.
    [SerializeField] private Vector2 moveOffset = new Vector2(2f, 0f);
    [SerializeField] private float cycleTime = 2.5f;

    private Vector3 startPosition;

    private void Awake()
    {
        // Save the placed scene position so designers can move the prefab and keep the same motion.
        startPosition = transform.position;

        if (!TryGetComponent(out Collider2D platformCollider))
        {
            platformCollider = gameObject.AddComponent<BoxCollider2D>();
        }

        platformCollider.isTrigger = false;
    }

    private void Update()
    {
        // PingPong creates a smooth back-and-forth value between 0 and 1.
        var t = Mathf.PingPong(Time.time / Mathf.Max(0.1f, cycleTime), 1f);
        transform.position = startPosition + (Vector3)(moveOffset * t);
    }
}
