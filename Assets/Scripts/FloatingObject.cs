using UnityEngine;

public class FloatingObject : MonoBehaviour
{
    public float floatStrength = 1.0f; // Adjust for stronger/weaker float
    public float minX = -5.0f; // Minimum X position boundary
    public float maxX = 5.0f;  // Maximum X position boundary
    public float minY = -3.0f; // Minimum Y position boundary
    public float maxY = 3.0f;  // Maximum Y position boundary

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // Apply an upward force to simulate floating
        rb.AddForce(Vector2.up * floatStrength);

        // Clamp the object's position within the defined boundaries
        Vector2 clampedPosition = rb.position;
        clampedPosition.x = Mathf.Clamp(clampedPosition.x, minX, maxX);
        clampedPosition.y = Mathf.Clamp(clampedPosition.y, minY, maxY);
        rb.MovePosition(clampedPosition);
    }
}
