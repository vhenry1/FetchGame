using UnityEngine;

public sealed class FetchTreatCollectible : MonoBehaviour
{
    private void Awake()
    {
        // Treats are optional pickups, so they should detect the ball without blocking it.
        if (!TryGetComponent(out Collider2D treatCollider))
        {
            treatCollider = gameObject.AddComponent<CircleCollider2D>();
        }

        treatCollider.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // The current reward is visual collection only; scoring can be added here later.
        if (other.GetComponent<FetchBallLauncher>() != null)
        {
            gameObject.SetActive(false);
            Debug.Log("Treat collected!");
        }
    }
}
