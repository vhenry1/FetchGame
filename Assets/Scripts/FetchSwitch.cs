using UnityEngine;

public sealed class FetchSwitch : MonoBehaviour
{
    // Assign one or more gates in the Inspector for this switch to control.
    [SerializeField] private FetchSwitchGate[] gates;
    [SerializeField] private bool opensGate = true;

    private bool activated;

    public void SetGates(params FetchSwitchGate[] controlledGates)
    {
        // Used by setup scripts or generated demo scenes to wire gates without using the Inspector.
        gates = controlledGates;
    }

    private void Awake()
    {
        // Switches are triggers so the ball can roll through while activating them.
        if (!TryGetComponent(out Collider2D switchCollider))
        {
            switchCollider = gameObject.AddComponent<CircleCollider2D>();
        }

        switchCollider.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Each switch activates once, and only the thrown ball can activate it.
        if (activated || other.GetComponent<FetchBallLauncher>() == null)
        {
            return;
        }

        activated = true;
        foreach (var gate in gates)
        {
            if (gate != null)
            {
                gate.SetOpen(opensGate);
            }
        }
    }
}
