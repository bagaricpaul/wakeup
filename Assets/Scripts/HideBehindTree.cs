using UnityEngine;

// Keeps track of how long the player has been hiding one of the trees near the Gray Tree
public class HideBehindTree : MonoBehaviour
{
    private int timer = 0;
    private bool playerInRange = false;

    public GameObject tree;
    private Animator animator;
    public GameObject clock;

    void Start()
    {
        animator = tree.GetComponent<Animator>();
        animator.Play("TreeAnimation_Uproot", 0, 0f); //FirstAnimation
        animator.speed = 0f;
    }

    private void Update()
    {
        if (timer % 500 == 0 && timer != 0)
        {
            Debug.Log(timer);
        }

        if (playerInRange)
        {
            timer++;
        }

        // After about 15-20 seconds, the tree will start running away
        if (timer == 3000)
        {
            animator.speed = 1f;
            clock.GetComponent<TriggerMove>().StartMoving();
            clock.GetComponent<ItemPickup>().readyToPickUp = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Other: " + other.gameObject.name);
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            timer = 0;
        }
    }
}
