using UnityEngine;

// This script is designed to control NPC animations based on movement,
// separate from the core NpcAI patrolling logic.
public class NpcAnimationController  : MonoBehaviour
{
    [Header("Animation References")]
    [Tooltip("The Animator component on the NPC.")]
    public Animator animator;
    [Tooltip("The Rigidbody2D component on the NPC, used to calculate speed.")]
    public Rigidbody2D rb; // Reference to the NPC's Rigidbody2D

    [Header("Animation Settings")]
    [Tooltip("Minimum speed to trigger walking animation.")]
    public float animationMovementThreshold = 0.05f; // Adjust this value

    // Private variable to store the last position for velocity calculation
    private Vector2 lastPosition;

    void Awake()
    {
        // Try to get Animator and Rigidbody2D if not assigned in Inspector
        if (animator == null)
        {
            animator = GetComponent<Animator>();
            if (animator == null)
            {
                Debug.LogError("NpcAnimationController: Animator not found on this GameObject. Please assign it in the Inspector or ensure it's on the same GameObject.", this);
                enabled = false; // Disable script if no animator
            }
        }

        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                Debug.LogError("NpcAnimationController: Rigidbody2D not found on this GameObject. Please assign it in the Inspector or ensure it's on the same GameObject.", this);
                enabled = false; // Disable script if no Rigidbody2D
            }
        }
    }

    void Start()
    {
        // Initialize lastPosition to current position to avoid a large initial velocity spike
        if (rb != null)
        {
            lastPosition = rb.position;
        }
    }

    void Update()
    {
        // Only proceed if both animator and rigidbody are valid
        if (animator == null || rb == null)
        {
            return;
        }

        UpdateAnimatorParameters();
    }

    /// <summary>
    /// Updates the Animator's "Speed" and "Direction" parameters based on NPC's movement.
    /// </summary>
    void UpdateAnimatorParameters()
    {
        // Calculate current velocity based on Rigidbody2D's position
        Vector2 currentVelocity = (rb.position - lastPosition) / Time.deltaTime;
        float currentSpeed = currentVelocity.magnitude;

        // Set the "Speed" parameter
        //animator.SetFloat("Speed", currentSpeed);

        if (currentSpeed > animationMovementThreshold)
        {
            // Determine forward/backward direction relative to the NPC's local X-axis
            // For 2D, transform.InverseTransformDirection converts a world-space vector
            // into the object's local space.
            // Assuming your sprite's "forward" is its local X-axis (right)
            Vector2 localVelocity = transform.InverseTransformDirection(currentVelocity);

            if (localVelocity.x > 0.01f) // Moving forward (right)
            {
                //animator.SetFloat("Direction", 1);
            }
            else if (localVelocity.x < -0.01f) // Moving backward (left)
            {
                //animator.SetFloat("Direction", -1);
            }
        }
    }
}