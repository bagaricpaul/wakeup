using UnityEngine;

// Handles talking to NPCs
public class InteractionTrigger : MonoBehaviour
{
    public string[] messageLines;
    public Sprite itemToGive;
    public bool givesItem;
    public string[] messageLinesAfterItem;

    private bool playerInRange = false;

    void Update()
    {
        TextBoxManager textBoxManager = GameObject.FindAnyObjectByType<TextBoxManager>();

        if (!textBoxManager.textBoxPanel.activeSelf && playerInRange && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space)))
        {
            textBoxManager.ShowMessages(messageLines);
            if (givesItem && (itemToGive != null))
            {
                InventoryManager inventory = FindAnyObjectByType<InventoryManager>();
                inventory.AddItem(itemToGive);

                StopGivingItem();
            }
        }
    }

    public void StopGivingItem()
    {
        givesItem = false;
        messageLines = messageLinesAfterItem;

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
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
        }
    }
}