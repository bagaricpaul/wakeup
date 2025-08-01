using UnityEngine;
using UnityEngine.EventSystems;

// Handles what happens when you drag the completed clock from your inventory to the bedside (Goes to ending)
public class ClockOnBed : MonoBehaviour, IDropHandler, IItemDropTarget
{
    public string[] messagesIncompleteClock;
    public string[] messagesCompleteClock;
    public string[] messagesOther;

    public GameObject objectClock;

    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedItem = eventData.pointerDrag;

        TextBoxManager textbox = GameObject.FindAnyObjectByType<TextBoxManager>();

        Debug.Log(droppedItem);

        // Show different messages depending on whether it is an incomplete clock, a complete clock, or a different item.
        if (droppedItem != null)
        {
            if (droppedItem.name == "Clock Parts all_2" || droppedItem.name == "Clock Parts all_4" || droppedItem.name == "Clock Parts all_5" ||
               droppedItem.name == "clock_combos_0" || droppedItem.name == "clock_combos_2" || droppedItem.name == "clock_combos_3")
            {
                textbox.ShowMessages(messagesIncompleteClock);
            }
            else if (droppedItem.name == "clock_complete_0")
            {
                objectClock.SetActive(true);
                textbox.ShowMessages(messagesCompleteClock, "EndCutScene"); // Do the last textboxes and go to the ending
            }
            else
            {
                textbox.ShowMessages(messagesOther);
            }
        }
    }

    public void OnItemDropped(PointerEventData eventData)
    {
        GameObject droppedItem = eventData.pointerDrag;

        TextBoxManager textbox = GameObject.FindAnyObjectByType<TextBoxManager>();

        Debug.Log(droppedItem);

        if (droppedItem != null)
        {
            if (droppedItem.name == "Clock Parts all_2" || droppedItem.name == "Clock Parts all_4" || droppedItem.name == "Clock Parts all_5" ||
               droppedItem.name == "clock_combos_0" || droppedItem.name == "clock_combos_2" || droppedItem.name == "clock_combos_3")
            {
                textbox.ShowMessages(messagesIncompleteClock);
            }
            else if (droppedItem.name == "clock_complete_0")
            {
                objectClock.SetActive(true);
                textbox.ShowMessages(messagesCompleteClock, "EndCutScene");
            }
            else
            {
                textbox.ShowMessages(messagesOther);
            }
        }
    }
}
