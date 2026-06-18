using UnityEngine;

public sealed class FetchDogGoal : MonoBehaviour
{
    // Makes the dog act as a goal area that completes the shot when the ball touches it.
    [SerializeField] private float catchRadius = 0.75f;

    private void Awake()
    {
        // Add a trigger collider automatically so the Dog object only needs this script attached.
        if (!TryGetComponent(out CircleCollider2D circle))
        {
            circle = gameObject.AddComponent<CircleCollider2D>();
        }

        circle.isTrigger = true;
        circle.radius = catchRadius;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // The ball launcher owns the shot state, so the dog simply tells it the goal was reached.
        if (other.TryGetComponent(out FetchBallLauncher launcher))
        {
            launcher.CompleteShot();
        }
    }
}
