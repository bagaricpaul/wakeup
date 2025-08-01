using Unity.VisualScripting;
using UnityEngine;

// Used by objects that start moving when triggered (and move to a target point)
public class TriggerMove : MonoBehaviour
{
    public Transform targetPoint;
    public float speed = 5f;

    private bool shouldMove = false;

    public bool triggeredByContact = false;
    public GameObject collisionTriggerObject;

    public bool triggeredByEvent = false;
    public GameObject eventTriggerObject;

    public delegate void OnFinishMove();
    public event OnFinishMove FinishedMoving;

    // Other scripts can trigger the movement by calling this method (can also be called from here if triggeredByContact or triggeredByEvent)
    public void StartMoving()
    {
        shouldMove = true;

        if (gameObject.name == "box1_0")
        {
            GetComponent<ClickTextBox>().messages = new string[] { "It's sinking... slowly..." };
        }
    }

    void Start()
    {
        if (triggeredByEvent && eventTriggerObject != null)
        {
            eventTriggerObject.GetComponent<TriggerMove>().FinishedMoving += StartMoving;
        }
    }

    void Update()
    {
        if (shouldMove && targetPoint != null)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPoint.position,
                speed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, targetPoint.position) < 0.01f)
            {
                shouldMove = false;
                if (FinishedMoving != null)
                {
                    FinishedMoving.Invoke();
                }

                if (gameObject.name == "box1_0")
                {
                    GetComponent<ClickTextBox>().messages = new string[] { "The box conveniently landed on the pressure plate." };
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!triggeredByContact)
        {
            return;
        }

        Debug.Log(gameObject.name + " OnTriggerEnter2D: [" + other.gameObject.name + "] [" + collisionTriggerObject.name + "]");
        if (other.gameObject.name == collisionTriggerObject.name)
        {
            StartMoving();
        }
    }
}
