using UnityEngine;
using UnityEngine.EventSystems;

// Used by objects to show a message whenever you drag and drop an item on it
public class DragMessage : MonoBehaviour, IDropHandler, IItemDropTarget
{
    public string[] messages;

    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedItem = eventData.pointerDrag;

        TextBoxManager textbox = GameObject.FindAnyObjectByType<TextBoxManager>();

        Debug.Log(droppedItem);

        if (droppedItem != null)
        {
            textbox.ShowMessages(messages);
        }
    }

    public void OnItemDropped(PointerEventData eventData)
    {
        GameObject droppedItem = eventData.pointerDrag;

        TextBoxManager textbox = GameObject.FindAnyObjectByType<TextBoxManager>();

        Debug.Log(droppedItem);

        if (droppedItem != null)
        {
            textbox.ShowMessages(messages);
        }
    }
}