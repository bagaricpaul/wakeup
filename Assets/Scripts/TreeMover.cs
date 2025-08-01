using UnityEngine;

// Move the tree while the running animation is playing
public class TreeMover : MonoBehaviour
{
    public float moveSpeed = 200f;
    private bool moving = false;

    void Update()
    {
        if (moving)
        {
            transform.position += Vector3.left * moveSpeed * Time.deltaTime;
        }
    }

    // Called after the uprooting animation is done
    public void StartMoving()
    {
        moving = true;
    }
}
