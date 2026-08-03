using System.Collections.Generic;
using UnityEngine;

public sealed class FetchPortal : MonoBehaviour
{
    // Link this to another portal in the Inspector to choose where the ball exits.
    [SerializeField] private FetchPortal linkedPortal;
    [SerializeField] private float exitSpeedMultiplier = 1f;
    [SerializeField] private float cooldownSeconds = 0.25f;

    // Shared cooldown prevents one ball from teleporting back and forth every physics frame.
    private static readonly Dictionary<Rigidbody2D, float> RecentTeleports = new Dictionary<Rigidbody2D, float>();

    public void SetLinkedPortal(FetchPortal portal)
    {
        linkedPortal = portal;
    }

    private void Awake()
    {
        // Portals need trigger colliders so the ball can enter without bouncing off the portal.
        if (!TryGetComponent(out Collider2D portalCollider))
        {
            portalCollider = gameObject.AddComponent<CircleCollider2D>();
        }

        portalCollider.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (linkedPortal == null || !other.TryGetComponent(out Rigidbody2D ballBody))
        {
            return;
        }

        if (RecentTeleports.TryGetValue(ballBody, out var readyTime) && Time.time < readyTime)
        {
            return;
        }

        RecentTeleports[ballBody] = Time.time + cooldownSeconds;
        // Move the Rigidbody directly so physics stays in control of the ball's position.
        ballBody.position = linkedPortal.transform.position;
        ballBody.linearVelocity *= exitSpeedMultiplier;
    }
}
