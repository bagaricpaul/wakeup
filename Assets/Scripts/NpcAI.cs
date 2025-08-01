// This script was developed with use of a generative AI tool.


using UnityEngine;
using System.Collections;

// Define the possible states for the NPC
public enum NpcState
{
    Patrol,     // NPC walks between predefined points
    IdleAtPoint, // NPC stops briefly at a patrol point
    Interact    // NPC has detected player, stops, and is ready to interact
}

public class NpcAI : MonoBehaviour
{
    [Header("AI State")]
    [Tooltip("The current state of the NPC.")]
    public NpcState currentState;

    [Header("Movement Settings")]
    [Tooltip("The movement speed of the NPC.")]
    public float moveSpeed = 1.5f; // Speed at which the NPC moves
    [Tooltip("Array of Transform points the NPC will patrol between.")]
    public Transform[] patrolPoints; // Drag empty GameObjects here in the inspector
    [Tooltip("Duration the NPC will idle at each patrol point before moving to the next.")]
    public float idleAtPointDuration = 3f; // How long to pause at a patrol point

    [Header("Detection Settings")]
    [Tooltip("The radius within which the NPC will stop and interact with the player.")]
    public float interactionRange = 2.5f; // How close the player needs to be to trigger interaction
    [Tooltip("The LayerMask for the player GameObject.")]
    public LayerMask playerLayer; // Set this in the inspector to your Player's Layer
    [Tooltip("The LayerMask for obstacles that the NPC should avoid.")]
    public LayerMask obstacleLayer; // Set this in the inspector to your Obstacle Layer

    [Header("Avoidance Settings")]
    [Tooltip("Length of the rays used for obstacle detection.")]
    public float avoidanceRayLength = 1.5f; // How far the NPC 'looks' for obstacles
    [Tooltip("Angle offset for side avoidance rays (in degrees).")]
    public float avoidanceRayAngle = 35f; // Angle of the side rays relative to forward
    [Tooltip("Speed multiplier for turning to avoid obstacles.")]
    public float avoidanceTurnSpeed = 2f; // How quickly the NPC adjusts direction for avoidance

    // These variables are now internal to the script for setting the Animator parameters.
    // They are used to control movement animations.
    private float moveX;
    private float moveY;
    private bool isMoving;

    // New boolean variables for specific idle facing directions
    // These will be set when the NPC is in the Interact state.
    private bool idleFaceUp;
    private bool idleFaceDown;
    private bool idleFaceLeft;
    private bool idleFaceRight;

    // Private variables for internal AI logic
    private Transform playerTransform; // Reference to the player's transform
    private Rigidbody2D rb;           // Reference to the NPC's Rigidbody2D
    private Animator animator;        // Reference to the NPC's Animator component
    private int currentPatrolPointIndex = 0; // Index of the current patrol point target
    private float currentIdleTimer;          // Timer for the IdleAtPoint state

    /// <summary>
    /// Called when the script instance is being loaded.
    /// Initializes references and finds the player.
    /// </summary>
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>(); // Get the Rigidbody2D component
        animator = GetComponent<Animator>(); // Get the Animator component

        // Ensure both components are found
        if (rb == null) Debug.LogError("Rigidbody2D not found on NPC! Please add a Rigidbody2D component.");
        if (animator == null) Debug.LogError("Animator not found on NPC! Please add an Animator component and assign an Animator Controller.");


        // Find the player GameObject by tag. Ensure your player GameObject has the "Player" tag assigned.
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
        }
        else
        {
            Debug.LogWarning("Player GameObject not found! Please ensure your player has the 'Player' tag.");
        }
    }

    /// <summary>
    /// Called on the frame when a script is enabled just before any Update methods are called the first time.
    /// Sets the initial state of the NPC.
    /// </summary>
    void Start()
    {
        // Start the NPC in the Patrol state by default
        ChangeState(NpcState.Patrol);
    }

    /// <summary>
    /// Update is called once per frame.
    /// This is where the main AI logic and state transitions are handled.
    /// </summary>
    void Update()
    {
        // Check if the player is within interaction range
        bool playerInInteractionRange = IsPlayerInRange(interactionRange);

        // State Machine Logic: Handle transitions based on current state and conditions
        switch (currentState)
        {
            case NpcState.Patrol:
                HandlePatrolState(playerInInteractionRange);
                break;
            case NpcState.IdleAtPoint:
                HandleIdleAtPointState(playerInInteractionRange);
                break;
            case NpcState.Interact:
                HandleInteractState(playerInInteractionRange);
                break;
        }

        // Update animation variables based on current velocity and state
        UpdateAnimationVariables();
    }

    /// <summary>
    /// Changes the current state of the NPC.
    /// Includes entry/exit logic for states.
    /// </summary>
    /// <param name="newState">The new state to transition to.</param>
    void ChangeState(NpcState newState)
    {
        // If already in the new state, do nothing
        if (currentState == newState) return;

        currentState = newState; // Update the current state

        // Perform any entry logic for the new state here
        switch (newState)
        {
            case NpcState.IdleAtPoint:
                currentIdleTimer = idleAtPointDuration; // Set the timer for idling
                rb.linearVelocity = Vector2.zero; // Stop NPC movement
                break;
            case NpcState.Interact:
                rb.linearVelocity = Vector2.zero; // Stop movement immediately when entering interact state
                // This is where you would trigger your dialogue or interaction prompt
                //Debug.Log("Guide NPC: Hello! I'm here to help.");
                // Example: Call a dialogue manager function: DialogueManager.Instance.StartDialogue(myDialogue);
                break;
            case NpcState.Patrol:
                // Ensure movement starts for patrol if it was stopped
                break;
        }

        // Debug.Log($"NPC changed state to: {currentState}"); // For debugging purposes
    }

    // --- State Handler Methods ---

    /// <summary>
    /// Handles the logic for the Patrol state.
    /// The NPC moves towards its current patrol point, avoiding obstacles.
    /// </summary>
    /// <param name="playerInInteractionRange">True if player is within interaction range.</param>
    void HandlePatrolState(bool playerInInteractionRange)
    {
        // If player is in interaction range, stop patrolling and interact
        if (playerInInteractionRange)
        {
            ChangeState(NpcState.Interact);
            return; // Exit early to avoid further patrol logic
        }

        // Check if patrol points are set up
        if (patrolPoints == null || patrolPoints.Length == 0)
        {
            rb.linearVelocity = Vector2.zero; // Stop if no patrol points
            return;
        }

        // Calculate the desired direction towards the current patrol point
        Vector2 targetPosition = patrolPoints[currentPatrolPointIndex].position;
        Vector2 desiredDirection = (targetPosition - (Vector2)transform.position).normalized;

        // Apply obstacle avoidance to the desired direction
        Vector2 finalDirection = GetAvoidanceDirection(desiredDirection);

        // Move the NPC towards the final calculated direction
        rb.linearVelocity = finalDirection * moveSpeed;

        // Check if the NPC has reached the current patrol point
        if (Vector2.Distance(transform.position, targetPosition) < 0.1f)
        {
            ChangeState(NpcState.IdleAtPoint); // Go to idle state at the point
        }
    }

    /// <summary>
    /// Handles the logic for the IdleAtPoint state.
    /// The NPC pauses for a short duration at a patrol point.
    /// </summary>
    /// <param name="playerInInteractionRange">True if player is within interaction range.</param>
    void HandleIdleAtPointState(bool playerInInteractionRange)
    {
        // If player is in interaction range, stop idling and interact
        if (playerInInteractionRange)
        {
            ChangeState(NpcState.Interact);
            return;
        }

        currentIdleTimer -= Time.deltaTime; // Decrease idle timer

        if (currentIdleTimer <= 0)
        {
            // Move to the next patrol point in the array, looping back to the start
            currentPatrolPointIndex = (currentPatrolPointIndex + 1) % patrolPoints.Length;
            ChangeState(NpcState.Patrol); // Resume patrolling
        }
    }

    /// <summary>
    /// Handles the logic for the Interact state.
    /// The NPC stops and waits for player interaction.
    /// </summary>
    /// <param name="playerInInteractionRange">True if player is within interaction range.</param>
    void HandleInteractState(bool playerInInteractionRange)
    {
        if (playerTransform == null)
        {
            ChangeState(NpcState.Patrol); // No player, resume patrolling
            return;
        }

        rb.linearVelocity = Vector2.zero; // Ensure NPC remains stopped

        // If player moves out of interaction range, resume patrolling
        if (!playerInInteractionRange)
        {
            ChangeState(NpcState.Patrol);
        }
        // No explicit animator calls here anymore; UpdateAnimationVariables will handle it based on state
    }

    /// <summary>
    /// Updates the Animator's parameters (moveX, moveY, isMoving, and idleFace directions)
    /// based on the NPC's current state and velocity.
    /// This version prioritizes the stronger cardinal direction for animation and sets
    /// specific idle facing booleans.
    /// </summary>
    void UpdateAnimationVariables()
    {
        if (animator == null) return; // Ensure Animator exists

        // Reset all animation parameters to default (idle/not moving)
        isMoving = false;
        moveX = 0f;
        moveY = 0f;
        idleFaceUp = false;
        idleFaceDown = false;
        idleFaceLeft = false;
        idleFaceRight = false;

        if (currentState == NpcState.Patrol)
        {
            // Only set movement animation variables if actually moving
            if (rb.linearVelocity.magnitude > 0.05f)
            {
                isMoving = true;
                // Determine the stronger cardinal direction for animation
                if (Mathf.Abs(rb.linearVelocity.x) > Mathf.Abs(rb.linearVelocity.y))
                {
                    moveX = Mathf.Sign(rb.linearVelocity.x);
                    moveY = 0f;
                }
                else
                {
                    moveX = 0f;
                    moveY = Mathf.Sign(rb.linearVelocity.y);
                }
            }
            // If not moving in Patrol state (e.g., just stopped), moveX/Y remain 0, isMoving remains false.
        }
        else if (currentState == NpcState.Interact)
        {
            // In Interact state, always stopped (isMoving = false), face player
            if (playerTransform != null)
            {
                Vector2 directionToPlayer = (playerTransform.position - transform.position).normalized;

                // Determine the stronger cardinal direction to face the player
                if (Mathf.Abs(directionToPlayer.x) > Mathf.Abs(directionToPlayer.y))
                {
                    // Horizontal facing is stronger
                    if (directionToPlayer.x > 0) idleFaceRight = true;
                    else idleFaceLeft = true;
                }
                else
                {
                    // Vertical facing is stronger or equal
                    if (directionToPlayer.y > 0) idleFaceUp = true;
                    else idleFaceDown = true;
                }

                // Also update moveX/moveY for consistency if a blend tree is used for idle,
                // or if you want to see the facing direction in the Animator.
                // For direct idle states, these might not be strictly necessary, but good for debugging/flexibility.
                
                //moveX = Mathf.Sign(directionToPlayer.x);
                //moveY = Mathf.Sign(directionToPlayer.y);
            }
        }
        // If currentState is IdleAtPoint, moveX/Y remain 0 and isMoving remains false (default values).

        // Explicitly set all Animator parameters once per frame
        animator.SetFloat("moveX", moveX);
        animator.SetFloat("moveY", moveY);
        animator.SetBool("isMoving", isMoving);
        animator.SetBool("idleFaceUp", idleFaceUp);
        animator.SetBool("idleFaceDown", idleFaceDown);
        animator.SetBool("idleFaceLeft", idleFaceLeft);
        animator.SetBool("idleFaceRight", idleFaceRight);

        // --- Debugging Logs for Animation Variables ---
        // These logs will help you see the values in the Unity Console
        // when the NPC is in the Interact state.
        if (currentState == NpcState.Interact)
        {
            //Debug.Log($"[NPC AI] Interact State: isMoving={isMoving}, idleFaceUp={idleFaceUp}, idleFaceDown={idleFaceDown}, idleFaceLeft={idleFaceLeft}, idleFaceRight={idleFaceRight}");
        }
        else if (currentState == NpcState.Patrol)
        {
            //Debug.Log($"[NPC AI] Patrol State: isMoving={isMoving}, moveX={moveX}, moveY={moveY}");
        }
        else if (currentState == NpcState.IdleAtPoint)
        {
            //Debug.Log($"[NPC AI] IdleAtPoint State: isMoving={isMoving}");
        }
        // --- End Debugging Logs ---
    }

    // --- Helper Methods ---

    /// <summary>
    /// Checks if the player is within a specified range of the NPC.
    /// </summary>
    /// <param name="range">The radius to check within.</param>
    /// <returns>True if the player is within range, false otherwise.</returns>
    bool IsPlayerInRange(float range)
    {
        if (playerTransform == null) return false;
        // Uses Physics2D.OverlapCircle to check for colliders on the playerLayer within the specified range.
        Collider2D hit = Physics2D.OverlapCircle(transform.position, range, playerLayer);
        return hit != null; // Returns true if a collider on the playerLayer is found
    }

    /// <summary>
    /// Calculates an adjusted movement direction to avoid obstacles.
    /// </summary>
    /// <param name="currentDirection">The NPC's current desired movement direction.</param>
    /// <returns>A new direction vector adjusted for obstacle avoidance.</returns>
    Vector2 GetAvoidanceDirection(Vector2 currentDirection)
    {
        // Cast three rays: forward, left, and right
        RaycastHit2D hitForward = Physics2D.Raycast(transform.position, currentDirection, avoidanceRayLength, obstacleLayer);
        RaycastHit2D hitRight = Physics2D.Raycast(transform.position, Quaternion.Euler(0, 0, -avoidanceRayAngle) * currentDirection, avoidanceRayLength, obstacleLayer);
        RaycastHit2D hitLeft = Physics2D.Raycast(transform.position, Quaternion.Euler(0, 0, avoidanceRayAngle) * currentDirection, avoidanceRayLength, obstacleLayer);

        // For visual debugging in the editor (will only show when Gizmos are enabled)
        //Debug.DrawRay(transform.position, currentDirection * avoidanceRayLength, Color.red); // Forward ray
        //Debug.DrawRay(transform.position, (Quaternion.Euler(0, 0, -avoidanceRayAngle) * currentDirection) * avoidanceRayLength, Color.blue); // Right ray
        //Debug.DrawRay(transform.position, (Quaternion.Euler(0, 0, avoidanceRayAngle) * currentDirection) * avoidanceRayLength, Color.blue); // Left ray

        Vector2 avoidanceDirection = currentDirection;

        // Prioritize avoiding direct forward obstacles
        if (hitForward.collider != null)
        {
            // If forward is blocked, try to turn towards the clearer side
            if (hitLeft.collider == null && hitRight.collider != null) // Left is clear, right is blocked
            {
                // Turn left
                avoidanceDirection = (Quaternion.Euler(0, 0, avoidanceTurnSpeed * Time.deltaTime) * currentDirection).normalized;
            }
            else if (hitLeft.collider != null && hitRight.collider == null) // Right is clear, left is blocked
            {
                // Turn right
                avoidanceDirection = (Quaternion.Euler(0, 0, -avoidanceTurnSpeed * Time.deltaTime) * currentDirection).normalized;
            }
            else // Both sides blocked or both clear (or only forward blocked), default to turning right
            {
                avoidanceDirection = (Quaternion.Euler(0, 0, -avoidanceTurnSpeed * Time.deltaTime) * currentDirection).normalized;
            }
        }
        else if (hitLeft.collider != null) // Obstacle on the left, but forward is clear
        {
            // Turn slightly right to move away from the left obstacle
            avoidanceDirection = (Quaternion.Euler(0, 0, -avoidanceTurnSpeed * Time.deltaTime) * currentDirection).normalized;
        }
        else if (hitRight.collider != null) // Obstacle on the right, but forward is clear
        {
            // Turn slightly left to move away from the right obstacle
            avoidanceDirection = (Quaternion.Euler(0, 0, avoidanceTurnSpeed * Time.deltaTime) * currentDirection).normalized;
        }

        return avoidanceDirection; // Return the potentially adjusted direction
    }

    /// <summary>
    /// Draws debugging gizmos in the Unity editor for visualization.
    /// </summary>
    void OnDrawGizmosSelected()
    {
        // Draw interaction range (green)
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, interactionRange);

        // Draw patrol points and lines between them (blue)
        if (patrolPoints != null)
        {
            Gizmos.color = Color.blue;
            for (int i = 0; i < patrolPoints.Length; i++)
            {
                if (patrolPoints[i] != null)
                {
                    Gizmos.DrawSphere(patrolPoints[i].position, 0.2f); // Draw a small sphere at each point
                    if (i < patrolPoints.Length - 1 && patrolPoints[i + 1] != null)
                    {
                        Gizmos.DrawLine(patrolPoints[i].position, patrolPoints[i + 1].position); // Draw line to next point
                    }
                }
            }
            // Draw a line from the last point back to the first to complete a loop
            if (patrolPoints.Length > 1 && patrolPoints[0] != null && patrolPoints[patrolPoints.Length - 1] != null)
            {
                Gizmos.DrawLine(patrolPoints[patrolPoints.Length - 1].position, patrolPoints[0].position);
            }
        }
    }
}
