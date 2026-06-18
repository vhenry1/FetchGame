using UnityEngine;

public sealed class FetchWaterReset : MonoBehaviour
{
    // Turns a water sprite into a hazard that sends the ball back to the launch point.
    private void Awake()
    {
        // Water should detect overlaps, not physically block the ball.
        if (!TryGetComponent(out Collider2D waterCollider))
        {
            waterCollider = gameObject.AddComponent<BoxCollider2D>();
        }

        waterCollider.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Reset only objects that have the ball launcher script.
        if (other.TryGetComponent(out FetchBallLauncher launcher))
        {
            launcher.ResetToLaunch();
        }
    }
}
