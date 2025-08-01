using UnityEngine;
using UnityEngine.EventSystems;

// Drag items in inventory onto other items to attempt to combine them
public class CombineItems : MonoBehaviour, IDropHandler, IItemDropTarget
{
    public Sprite clockBaseInsides, clockBaseBell, clockInsidesBell, clockComplete;

    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedItem = eventData.pointerDrag;
        if (droppedItem != null)
        {
            Debug.Log("Dropped " + gameObject.name + " on " + droppedItem.name);

            InventoryManager inventory = GameObject.FindAnyObjectByType<InventoryManager>();
            TextBoxManager textbox = GameObject.FindAnyObjectByType<TextBoxManager>();

            string item1 = gameObject.name;
            string item2 = droppedItem.name;

            string clockBase = "Clock Parts all_2";
            string clockBell = "Clock Parts all_4";
            string clockInsides = "Clock Parts all_5";

            if (checkMatch(item1, item2, clockBase, clockBell))
            {
                Destroy(gameObject);
                Destroy(droppedItem);
                inventory.AddItem(clockBaseBell);
                textbox.ShowMessages(new string[] { "You put the clock's bell on top of its base!" });
            }

            if (checkMatch(item1, item2, clockBase, clockInsides))
            {
                Destroy(gameObject);
                Destroy(droppedItem);
                inventory.AddItem(clockBaseInsides);
                textbox.ShowMessages(new string[] { "You put the gears inside the clock!" });
            }

            if (checkMatch(item1, item2, clockBell, clockInsides))
            {
                Destroy(gameObject);
                Destroy(droppedItem);
                inventory.AddItem(clockInsidesBell);
                textbox.ShowMessages(new string[] { "You put the clock's bell above its inside parts!" });
            }

            string clockBaseBellStr = "clock_combos_0";
            string clockBaseInsidesStr = "clock_combos_2";
            string clockInsidesBellStr = "clock_combos_3";

            if (checkMatch(item1, item2, clockBaseBellStr, clockInsides) ||
                checkMatch(item1, item2, clockBaseInsidesStr, clockBell) ||
                checkMatch(item1, item2, clockInsidesBellStr, clockBase))
            {
                Destroy(gameObject);
                Destroy(droppedItem);
                inventory.AddItem(clockComplete);
                textbox.ShowMessages(new string[] { "The clock is finally complete! Now bring it back to your bed!" });
            }

            textbox.ShowMessages(new string[] { "Those items cannot be combined!" });
        }
    }

    public void OnItemDropped(PointerEventData eventData)
    {
        GameObject droppedItem = eventData.pointerDrag;
        if (droppedItem != null)
        {
            Debug.Log("Dropped " + gameObject.name + " on " + droppedItem.name);

            InventoryManager inventory = GameObject.FindAnyObjectByType<InventoryManager>();
            TextBoxManager textbox = GameObject.FindAnyObjectByType<TextBoxManager>();

            string item1 = gameObject.name;
            string item2 = droppedItem.name;

            string clockBase = "Clock Parts all_2";
            string clockBell = "Clock Parts all_4";
            string clockInsides = "Clock Parts all_5";

            if (checkMatch(item1, item2, clockBase, clockBell))
            {
                Destroy(gameObject);
                Destroy(droppedItem);
                inventory.AddItem(clockBaseBell);
                textbox.ShowMessages(new string[] { "You put the clock's bell on top of its base!" });
            }

            if (checkMatch(item1, item2, clockBase, clockInsides))
            {
                Destroy(gameObject);
                Destroy(droppedItem);
                inventory.AddItem(clockBaseInsides);
                textbox.ShowMessages(new string[] { "You put the gears inside the clock!" });
            }

            if (checkMatch(item1, item2, clockBell, clockInsides))
            {
                Destroy(gameObject);
                Destroy(droppedItem);
                inventory.AddItem(clockInsidesBell);
                textbox.ShowMessages(new string[] { "You put the clock's bell above its inside parts!" });
            }

            string clockBaseBellStr = "clock_combos_0";
            string clockBaseInsidesStr = "clock_combos_2";
            string clockInsidesBellStr = "clock_combos_3";

            if (checkMatch(item1, item2, clockBaseBellStr, clockInsides) ||
                checkMatch(item1, item2, clockBaseInsidesStr, clockBell) ||
                checkMatch(item1, item2, clockInsidesBellStr, clockBase))
            {
                Destroy(gameObject);
                Destroy(droppedItem);
                inventory.AddItem(clockComplete);
                textbox.ShowMessages(new string[] { "The clock is finally complete! Now bring it back to your bed!" });
            }

            textbox.ShowMessages(new string[] { "Those items cannot be combined!" });
        }
    }

    private bool checkMatch(string item1, string item2, string match1, string match2)
    {
        if ((item1 == match1 && item2 == match2) || (item2 == match1 && item1 == match2))
        {
            return true;
        }

        return false;
    }
}
