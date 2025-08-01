using UnityEngine;
using UnityEngine.EventSystems;

// When dragging scissors onto seaweed, you cut them and they get sent flying upwards.
public class CutSeaweed : MonoBehaviour, IDropHandler, IItemDropTarget
{
    private bool shouldMove = false;
    public float speed;
    public GameObject box;

    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedItem = eventData.pointerDrag;
        if (droppedItem != null)
        {
            if (droppedItem.name == "scissors_0")
            {
                shouldMove = true;
                if (box != null)
                {
                    box.GetComponent<TriggerMove>().StartMoving();
                }
            }
        }
    }

    void Update()
    {
        if (shouldMove)
        {
            transform.position += Vector3.up * speed * Time.deltaTime;
        }
    }

    public void OnItemDropped(PointerEventData eventData)
    {
        GameObject droppedItem = eventData.pointerDrag;
        if (droppedItem != null)
        {
            if (droppedItem.name == "scissors_0")
            {
                shouldMove = true;
                if (box != null)
                {
                    box.GetComponent<TriggerMove>().StartMoving();
                }
            }
        }
    }
}