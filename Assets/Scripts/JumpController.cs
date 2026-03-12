using UnityEngine;

/// <summary>
/// Handles jumping mechanics for a character.
/// </summary>
public class JumpController : MonoBehaviour
{
    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float jumpDistance = 5f; // Estimated horizontal jump distance
    [SerializeField] private int maxJumps = 1; // 1 = single jump, 2 = double jump, etc.
    [SerializeField] private float jumpCooldown = 0.2f; // Minimum time between jumps

    [Header("Ground Detection")]
    [SerializeField] private LayerMask groundLayer = 1;
    [SerializeField] private Transform groundCheckPoint;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private bool drawGizmos = true;

    [Header("Jump Modifiers")]
    [SerializeField] private bool variableJumpHeight = true; // Hold jump for higher jumps
    [SerializeField] private float minJumpForce = 5f; // Minimum jump force when tapping
    [SerializeField] private float jumpHoldTime = 0.3f; // Max time to hold for full jump

    // Private variables
    private Rigidbody2D rb;
    private bool isGrounded;
    private int jumpsRemaining;
    private float jumpPressTime = -1f;
    private bool jumpPressed;
    private float lastJumpTime = -1f;

    // Public properties
    public bool IsGrounded => isGrounded;
    public int JumpsRemaining => jumpsRemaining;
    public float EstimatedJumpDistance => GetEstimatedJumpDistance();
    public float CurrentJumpForce => GetCurrentJumpForce();

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (rb == null)
        {
            Debug.LogError("JumpController requires a Rigidbody2D component!");
            enabled = false;
            return;
        }

        // Auto-create ground check point if not set
        if (groundCheckPoint == null)
        {
            CreateGroundCheckPoint();
        }

        jumpsRemaining = maxJumps;
    }

    private void Update()
    {
        // Check if we're on the ground
        CheckGrounded();

        // Handle jump input
        HandleJumpInput();
    }

    private void CreateGroundCheckPoint()
    {
        GameObject checkPoint = new GameObject("GroundCheck");
        checkPoint.transform.parent = transform;
        checkPoint.transform.localPosition = new Vector3(0, -0.5f, 0);
        groundCheckPoint = checkPoint.transform;
    }

    private void CheckGrounded()
    {
        bool wasGrounded = isGrounded;
        isGrounded = Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius, groundLayer);

        // Reset jumps when landing
        if (isGrounded && !wasGrounded)
        {
            jumpsRemaining = maxJumps;
        }
    }

    private void HandleJumpInput()
    {
        // Jump press
        if (Input.GetButtonDown("Jump") && CanJump())
        {
            jumpPressed = true;
            jumpPressTime = Time.time;

            if (!variableJumpHeight)
            {
                PerformJump(jumpForce);
            }
        }

        // Variable jump height - release early for smaller jump
        if (variableJumpHeight && jumpPressed && Input.GetButtonUp("Jump"))
        {
            float pressDuration = Time.time - jumpPressTime;
            float holdPercent = Mathf.Clamp01(pressDuration / jumpHoldTime);
            float actualJumpForce = Mathf.Lerp(minJumpForce, jumpForce, holdPercent);

            PerformJump(actualJumpForce);
            jumpPressed = false;
        }

        // Timeout for variable jump
        if (variableJumpHeight && jumpPressed && Time.time - jumpPressTime > jumpHoldTime)
        {
            PerformJump(jumpForce);
            jumpPressed = false;
        }
    }

    private bool CanJump()
    {
        // Check cooldown
        if (Time.time - lastJumpTime < jumpCooldown)
            return false;

        // Check if we have jumps remaining
        return jumpsRemaining > 0;
    }

    private void PerformJump(float force)
    {
        // Apply jump force
        rb.velocity = new Vector2(rb.velocity.x, force);

        // Update jump tracking
        jumpsRemaining--;
        lastJumpTime = Time.time;

        // Trigger any jump events
        OnJumpPerformed(force);

        Debug.Log($"Jump performed with force: {force:F1}, jumps remaining: {jumpsRemaining}");
    }

    private void OnJumpPerformed(float force)
    {
        // This method can be overridden or used for events
        // For example, play sound, animation, particles, etc.
    }

    private float GetCurrentJumpForce()
    {
        if (!variableJumpHeight || !jumpPressed)
            return 0f;

        float pressDuration = Time.time - jumpPressTime;
        float holdPercent = Mathf.Clamp01(pressDuration / jumpHoldTime);
        return Mathf.Lerp(minJumpForce, jumpForce, holdPercent);
    }

    /// <summary>
    /// Gets the estimated horizontal jump distance based on current settings
    /// </summary>
    public float GetEstimatedJumpDistance()
    {
        float timeInAir = (2 * jumpForce) / Mathf.Abs(Physics2D.gravity.y);
        HorizontalMover mover = GetComponent<HorizontalMover>();
        float horizontalSpeed = mover != null ? mover.GetSpeed() : 5f;

        return horizontalSpeed * timeInAir;
    }

    /// <summary>
    /// Manually trigger a jump
    /// </summary>
    public bool TryJump()
    {
        if (CanJump())
        {
            PerformJump(jumpForce);
            return true;
        }
        return false;
    }

    /// <summary>
    /// Reset jump count (useful for power-ups, etc.)
    /// </summary>
    public void ResetJumps()
    {
        jumpsRemaining = maxJumps;
    }

    /// <summary>
    /// Temporarily modify max jumps
    /// </summary>
    public void SetMaxJumps(int newMax, bool resetCurrent = true)
    {
        maxJumps = newMax;
        if (resetCurrent)
        {
            jumpsRemaining = maxJumps;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!drawGizmos || groundCheckPoint == null)
            return;

        // Draw ground check sphere
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(groundCheckPoint.position, groundCheckRadius);

        // Draw jump arc
        if (rb != null)
        {
            Gizmos.color = Color.yellow;
            Vector2 startPos = transform.position;
            float timeStep = 0.1f;
            float timeInAir = (2 * jumpForce) / Mathf.Abs(Physics2D.gravity.y);

            // Get horizontal speed from mover if available
            HorizontalMover mover = GetComponent<HorizontalMover>();
            float horizontalSpeed = mover != null ? mover.GetSpeed() : 5f;

            // Determine direction based on sprite flip or last input
            float direction = 1f;
            if (mover != null)
            {
                direction = mover.GetFacingDirection();
            }

            Vector2 prevPoint = startPos;
            for (float t = 0; t < timeInAir; t += timeStep)
            {
                float x = horizontalSpeed * direction * t;
                float y = jumpForce * t - 0.5f * Mathf.Abs(Physics2D.gravity.y) * t * t;
                Vector2 point = startPos + new Vector2(x, y);

                // Stop if we're below ground
                if (y < 0)
                    break;

                Gizmos.DrawLine(prevPoint, point);
                prevPoint = point;
            }
        }
    }
}

// Extension class to work with HorizontalMover
public static class HorizontalMoverExtensions
{
    public static float GetSpeed(this HorizontalMover mover)
    {
        // You'll need to add this property to HorizontalMover
        // or use reflection to access the private speed field
        return 5f; // Default fallback
    }

    public static float GetFacingDirection(this HorizontalMover mover)
    {
        // Returns 1 for right, -1 for left
        // You'll need to add this to HorizontalMover
        return 1f; // Default fallback
    }
}