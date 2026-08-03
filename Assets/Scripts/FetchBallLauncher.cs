using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public sealed class FetchBallLauncher : MonoBehaviour
{
    // Handles the ball's pullback aiming, launch, reset, and trajectory preview.
    [Header("Scene References")]
    [SerializeField] private Camera aimCamera;
    [SerializeField] private Transform dogTarget;

    [Header("Throwing")]
    [SerializeField] private float launchPower = 3.85f;
    [SerializeField] private float maxPullDistance = 2.4f;
    [SerializeField] private float pickupRadius = 1.1f;
    [SerializeField] private float minLaunchSpeed = 1f;
    [SerializeField] private float resetBelowY = -7f;
    [SerializeField] private float stopResetDelay = 1.25f;

    [Header("Trajectory Guide")]
    [SerializeField] private int dotCount = 22;
    [SerializeField] private float dotTimeStep = 0.1f;
    [SerializeField] private float dotScale = 0.12f;
    [SerializeField] private Color dotColor = new Color(1f, 1f, 1f, 0.78f);
    [SerializeField] private LayerMask trajectoryCollisionMask = ~0;

    private readonly List<SpriteRenderer> trajectoryDots = new List<SpriteRenderer>();
    private Rigidbody2D ballBody;
    private Collider2D ballCollider;
    private LevelAttemptManager levelManager;
    private Vector2 launchPosition;
    private Vector2 pendingVelocity;
    private bool isDragging;
    private bool isFlying;
    private bool goalReached;
    private float stoppedTimer;
    private float ballRadius = 0.25f;

    private void Awake()
    {
        // Cache required components and fall back to common scene objects if fields are not wired.
        ballBody = GetComponent<Rigidbody2D>();
        ballCollider = GetComponent<Collider2D>();
        aimCamera = aimCamera != null ? aimCamera : Camera.main;

        if (dogTarget == null)
        {
            var dog = GameObject.Find("Dog");
            dogTarget = dog != null ? dog.transform : null;
        }

        levelManager = FindFirstObjectByType<LevelAttemptManager>();
        if (levelManager == null)
        {
            levelManager = new GameObject("Level Attempt Manager").AddComponent<LevelAttemptManager>();
        }

        levelManager.RegisterLauncher(this);

        launchPosition = transform.position;
        ballRadius = GetWorldRadius();
        ConfigureBallForAiming();
        CreateTrajectoryDots();
    }

    private void Update()
    {
        // R restarts the whole level so limited-ball attempts cannot be bypassed by free resets.
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            levelManager.RestartLevel();
            return;
        }

        if (goalReached || levelManager.IsLevelEnded)
        {
            return;
        }

        HandlePointerInput();
        CheckFlightState();
    }

    // Called by the dog goal when the ball reaches the target.
    public void CompleteShot()
    {
        if (goalReached)
        {
            return;
        }

        goalReached = true;
        isFlying = false;
        ballBody.linearVelocity = Vector2.zero;
        ballBody.angularVelocity = 0f;
        HideTrajectory();
        levelManager.CompleteLevel();
    }

    // Public reset hook for hazards like water.
    public void ResetToLaunch()
    {
        HandleMissAndMaybeReset();
    }

    private void HandlePointerInput()
    {
        // The ball can only be grabbed while it is waiting at the launch point.
        if (isFlying || aimCamera == null || !levelManager.CanThrow)
        {
            return;
        }

        var pointerWorld = GetPointerWorldPosition();

        if (PrimaryPressedThisFrame())
        {
            // Only start aiming if the player clicked or tapped close enough to the ball.
            isDragging = Vector2.Distance(pointerWorld, transform.position) <= pickupRadius;
        }

        if (isDragging && PrimaryIsPressed())
        {
            // Drag away from the launch point, then invert that pull to launch forward.
            var pullVector = Vector2.ClampMagnitude(pointerWorld - launchPosition, maxPullDistance);
            transform.position = launchPosition + pullVector;
            pendingVelocity = -pullVector * launchPower;
            DrawTrajectory(transform.position, pendingVelocity);
        }

        if (isDragging && PrimaryReleasedThisFrame())
        {
            TryLaunch();
        }
    }

    private void TryLaunch()
    {
        // Tiny flicks are treated as cancels so the ball does not dribble off the start point.
        isDragging = false;
        HideTrajectory();

        if (pendingVelocity.magnitude < minLaunchSpeed)
        {
            ResetShot();
            return;
        }

        if (!levelManager.TryUseBall())
        {
            ResetShot();
            return;
        }

        isFlying = true;
        stoppedTimer = 0f;
        ballBody.bodyType = RigidbodyType2D.Dynamic;
        ballBody.linearVelocity = pendingVelocity;
        // Spin the ball a bit so the throw has more physical feedback.
        ballBody.angularVelocity = -pendingVelocity.x * 45f;
    }

    private void CheckFlightState()
    {
        if (!isFlying)
        {
            return;
        }

        if (dogTarget != null && Vector2.Distance(transform.position, dogTarget.position) <= 0.75f)
        {
            // Backup win check in case the trigger is missed by a fast or oddly angled hit.
            CompleteShot();
            return;
        }

        if (transform.position.y < resetBelowY)
        {
            HandleMissAndMaybeReset();
            return;
        }

        if (ballBody.linearVelocity.magnitude <= 0.08f)
        {
            // If the ball settles without reaching the dog, reset after a short pause.
            stoppedTimer += Time.deltaTime;
            if (stoppedTimer >= stopResetDelay)
            {
                HandleMissAndMaybeReset();
            }
        }
        else
        {
            stoppedTimer = 0f;
        }
    }

    private void HandleMissAndMaybeReset()
    {
        var canContinue = levelManager.ResolveMiss();
        ResetShot();

        if (!canContinue)
        {
            HideTrajectory();
        }
    }

    private void ResetShot()
    {
        goalReached = false;
        isFlying = false;
        isDragging = false;
        stoppedTimer = 0f;
        pendingVelocity = Vector2.zero;
        HideTrajectory();
        ConfigureBallForAiming();
    }

    private void ConfigureBallForAiming()
    {
        // Kinematic keeps gravity from pulling the ball down while the player is lining up.
        ballBody.bodyType = RigidbodyType2D.Kinematic;
        ballBody.linearVelocity = Vector2.zero;
        ballBody.angularVelocity = 0f;
        ballBody.rotation = 0f;
        transform.position = launchPosition;
    }

    private Vector2 GetPointerWorldPosition()
    {
        var pointer = aimCamera.ScreenToWorldPoint(GetPointerScreenPosition());
        return new Vector2(pointer.x, pointer.y);
    }

    private Vector2 GetPointerScreenPosition()
    {
        // Supports both mouse and touchscreen input through Unity's newer Input System.
        if (Mouse.current != null)
        {
            return Mouse.current.position.ReadValue();
        }

        if (Touchscreen.current != null)
        {
            return Touchscreen.current.primaryTouch.position.ReadValue();
        }

        return Vector2.zero;
    }

    private bool PrimaryPressedThisFrame()
    {
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame ||
            Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame;
    }

    private bool PrimaryIsPressed()
    {
        return Mouse.current != null && Mouse.current.leftButton.isPressed ||
            Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed;
    }

    private bool PrimaryReleasedThisFrame()
    {
        return Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame ||
            Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasReleasedThisFrame;
    }

    private void DrawTrajectory(Vector2 startPosition, Vector2 startVelocity)
    {
        // Predict the ball path using the same gravity scale the real Rigidbody2D will use.
        var gravity = Physics2D.gravity * ballBody.gravityScale;
        var previousPoint = startPosition;

        for (var i = 0; i < trajectoryDots.Count; i++)
        {
            var time = (i + 1) * dotTimeStep;
            var nextPoint = startPosition + startVelocity * time + 0.5f * gravity * time * time;

            if (HitsLevel(previousPoint, nextPoint, out var hitPoint))
            {
                // Stop drawing dots after the first wall or floor hit so the guide reads clearly.
                trajectoryDots[i].transform.position = hitPoint;
                trajectoryDots[i].enabled = true;

                for (var j = i + 1; j < trajectoryDots.Count; j++)
                {
                    trajectoryDots[j].enabled = false;
                }

                return;
            }

            trajectoryDots[i].transform.position = nextPoint;
            trajectoryDots[i].enabled = true;
            previousPoint = nextPoint;
        }
    }

    private bool HitsLevel(Vector2 from, Vector2 to, out Vector2 hitPoint)
    {
        // CircleCast makes the preview account for the ball's size instead of tracing a thin line.
        var movement = to - from;
        var distance = movement.magnitude;
        hitPoint = to;

        if (distance <= Mathf.Epsilon)
        {
            return false;
        }

        var hits = Physics2D.CircleCastAll(from, ballRadius, movement / distance, distance, trajectoryCollisionMask);
        foreach (var hit in hits)
        {
            if (hit.collider == null || hit.collider == ballCollider || hit.collider.isTrigger)
            {
                continue;
            }

            hitPoint = hit.point;
            return true;
        }

        return false;
    }

    private void CreateTrajectoryDots()
    {
        // Dots are created once and toggled on/off while aiming to avoid runtime allocations.
        var dotSprite = CreateDotSprite();

        for (var i = 0; i < dotCount; i++)
        {
            var dot = new GameObject("Trajectory Dot " + (i + 1));
            dot.transform.SetParent(transform.parent, false);
            dot.transform.localScale = Vector3.one * dotScale;

            var renderer = dot.AddComponent<SpriteRenderer>();
            renderer.sprite = dotSprite;
            renderer.color = dotColor;
            renderer.sortingOrder = 10;
            renderer.enabled = false;
            trajectoryDots.Add(renderer);
        }
    }

    private void HideTrajectory()
    {
        foreach (var dot in trajectoryDots)
        {
            dot.enabled = false;
        }
    }

    private float GetWorldRadius()
    {
        // The trajectory collision check needs the ball radius in world units.
        if (ballCollider is CircleCollider2D circle)
        {
            return circle.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.y);
        }

        return Mathf.Max(ballCollider.bounds.extents.x, ballCollider.bounds.extents.y);
    }

    private Sprite CreateDotSprite()
    {
        // Generates a small white circle sprite so the guide does not need an imported asset.
        const int size = 32;
        var texture = new Texture2D(size, size);
        var center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        var radius = size * 0.42f;

        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var distance = Vector2.Distance(new Vector2(x, y), center);
                texture.SetPixel(x, y, distance <= radius ? Color.white : Color.clear);
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
