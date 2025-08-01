using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float BASE_SPEED = 5f;

    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (rb == null)
        {
            Debug.LogError("Rigidbody2D not found on this GameObject! Please add one.", this);
        }
        if (animator == null)
        {
            Debug.LogError("Animator not found on this GameObject! Please add one and an Animator Controller.", this);
        }
    }

    void Update()
    {
        // --- Input Handling ---
        movement.x = Input.GetAxisRaw("Horizontal"); // A/D or Left/Right
        movement.y = Input.GetAxisRaw("Vertical");   // W/S or Up/Down

        // Normalize movement to prevent faster diagonal movement
        movement = movement.normalized;

        // --- Animator Parameter Updates ---
        if (animator != null) // Only try to set parameters if an Animator exists
        {
            if (movement.x != 0 || movement.y != 0) // If there's any movement input
            {
                animator.SetBool("IsMoving", true);

                // Prioritize animation direction:
                // If moving more vertically than horizontally, use Y for animation
                if (Mathf.Abs(movement.y) > Mathf.Abs(movement.x))
                {
                    animator.SetFloat("MoveY", movement.y);
                    animator.SetFloat("MoveX", 0); // Ensure X is zeroed out
                }
                // If moving more horizontally than vertically, or equally, use X for animation
                else
                {
                    animator.SetFloat("MoveX", movement.x);
                    animator.SetFloat("MoveY", 0); // Ensure Y is zeroed out
                }
            }
            else // No movement input, so the character is idle
            {
                animator.SetBool("IsMoving", false);
                 animator.SetFloat("MoveX", 0);
                 animator.SetFloat("MoveY", 0);
            }
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * BASE_SPEED * Time.fixedDeltaTime);
    }

    /*
    public IEnumerator SpeedChange(float newSpeed, float timeInSecs)
    {
        float originalSpeed = BASE_SPEED; // Store original speed before changing
        BASE_SPEED = newSpeed; // Apply the new speed
        yield return new WaitForSeconds(timeInSecs); // Wait for the specified duration
        BASE_SPEED = originalSpeed; // Revert to the original speed
    }
    */
}