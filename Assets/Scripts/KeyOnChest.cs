using UnityEngine;
using UnityEngine.EventSystems;

// When you drop the key on the chest, the chest opens.
public class KeyOnChest : MonoBehaviour, IDropHandler, IItemDropTarget
{
    public Sprite clockIcon;
    public string[] messages;
    public GameObject player;

    public bool alreadyDone = false;
    public string[] alreadyDoneMessages;

    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedItem = eventData.pointerDrag;
        if (droppedItem != null)
        {
            if (droppedItem.name == "key_0")
            {
                if (!alreadyDone)
                {
                    // If the chest is closed, open it and freeze the player until it is done opening.
                    gameObject.GetComponent<Animator>().SetTrigger("OpenChest");
                    player.GetComponent<PlayerController>().enabled = false;
                    alreadyDone = true;
                }
                else
                {
                    // If the chest is already open, let the player know.
                    TextBoxManager textbox = GameObject.FindAnyObjectByType<TextBoxManager>();
                    textbox.ShowMessages(alreadyDoneMessages);
                }
            }
        }
    }

    public void OnItemDropped(PointerEventData eventData)
    {

    }

    // Called when the chest-opening animation is complete
    public void OnChestOpened()
    {
        InventoryManager inventory = GameObject.FindAnyObjectByType<InventoryManager>();
        inventory.AddItem(clockIcon);

        TextBoxManager textbox = GameObject.FindAnyObjectByType<TextBoxManager>();
        textbox.ShowMessages(messages);

        // Show a different message if the player ever clicks on it again
        GetComponent<ClickTextBox>().messages = new string[] { "How did a piece of my clock get in there in the first place? " };
    }

}