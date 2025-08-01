using UnityEngine;
using UnityEngine.EventSystems;

public class DisappearWallHandler : MonoBehaviour, IDropHandler
{
    public TextBoxManager textBoxManager;
    public string[] messages;
    public bool done = false;

    public GameObject hiddenItem; // Assign in Inspector: the item hidden behind the wall
    private SpriteRenderer spriteRenderer;
    private Collider2D col;

    public void OnDrop(PointerEventData eventData)
    {
        // avoiding null reference
        if (textBoxManager == null)
        {
            textBoxManager = FindFirstObjectByType<TextBoxManager>();
            if (textBoxManager == null)
            {
                Debug.LogError("TextBoxManager not found in the scene.");
                return;
            }
        }
        
        GameObject droppedItem = eventData.pointerDrag;
        if (droppedItem != null  && !done)
        {
            Debug.Log("Item dropped on: " + gameObject.name);

            Debug.Log(droppedItem.name);

            if (droppedItem.name == "Inside_C_window-tall-gray")
            {
                if (messages != null && messages.Length > 0)
                {
                    textBoxManager.ShowMessages(messages);
                }
                else
                {
                    Debug.LogWarning("No messages assigned to this DisappearWallHandler.");
                }
        
                // Hide the wall, revealing the hidden item,
                // and make the hidden item clickable
                spriteRenderer = GetComponent<SpriteRenderer>();
                if (spriteRenderer != null)
                {
                    spriteRenderer.enabled = false; // Hide the wall
                }
                else
                {
                    Debug.LogWarning("SpriteRenderer not found on the wall object.");
                }

                // Reveal and enable interaction with the hidden item
                if (hiddenItem != null)
                {
                    Collider2D hiddenCol = hiddenItem.GetComponent<Collider2D>();
                    if (hiddenCol != null)
                    {
                        hiddenCol.enabled = true; // Make it clickable
                    }
                    else
                    {
                        Debug.LogWarning("Hidden item has no Collider2D attached.");
                    }
                }
                else
                {
                    Debug.LogWarning("No hiddenItem assigned.");
                }

                done = true; // Mark as done to prevent further interactions
                Debug.Log("Done status set to true.");

            }
            else
            {
                Debug.Log("Dropped item is not the correct one.");
            }
        }
    }
}
