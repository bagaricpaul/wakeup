using UnityEngine;
using UnityEngine.EventSystems;

// Handles watering the sprout when the watering can is dropped on it
public class WaterSproutHandler : MonoBehaviour, IDropHandler, IItemDropTarget
{
    public TextBoxManager textBoxManager;
    public string[] messages;
    public string[] messagesDone;
    public bool done = false; // Needs to know if the forest level is done. If so, the sprout cannot be watered again

    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedItem = eventData.pointerDrag;
        if (droppedItem != null)
        {
            Debug.Log("Item dropped on: " + gameObject.name);

            Debug.Log(droppedItem.name);

            if (droppedItem.name == "watering_can_0" && !done)
            {
                textBoxManager.ShowMessages(messages, "ForestPuzzle");
            }

            if (droppedItem.name == "watering_can_0" && done)
            {
                textBoxManager.ShowMessages(messagesDone);
            }
        }
    }

    public void OnItemDropped(PointerEventData eventData)
    {
        GameObject droppedItem = eventData.pointerDrag;
        if (droppedItem != null)
        {
            Debug.Log("Item dropped on: " + gameObject.name);

            Debug.Log(droppedItem.name);

            if (droppedItem.name == "watering_can_0" && !done)
            {
                textBoxManager.ShowMessages(messages, "ForestPuzzle");
            }

            if (droppedItem.name == "watering_can_0" && done)
            {
                textBoxManager.ShowMessages(messagesDone);
            }
        }
    }
}
