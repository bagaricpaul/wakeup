using System.Runtime.InteropServices;
//using UnityEditor.Tilemaps;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float speed;
    [SerializeField] private float leftPatrolX, rightPatrolX;
    [SerializeField] private int facingDirection = -1;

    // Update is called once per frame
    void Update()
    {

        if (transform.position.x > rightPatrolX || transform.position.x < leftPatrolX)
            Flip();

        rb.linearVelocity = Vector2.right * speed * facingDirection;
    }

    void Flip()
    {
        transform.Rotate(0, 180, 0);
        facingDirection *= -1;
    }
}
