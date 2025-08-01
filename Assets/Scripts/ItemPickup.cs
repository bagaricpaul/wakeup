using System;
using UnityEngine;

// Object can be clicked on to be removed from the world and added to inventory
public class ItemPickup : MonoBehaviour
{
    public Sprite itemIcon;

    public TextBoxManager textBoxManager;
    public string[] messagePickup;

    public bool readyToPickUp = true;
    public string[] messageCannotPickup;

    public bool switchScenesAfterPickup = false;
    public string sceneDestination;

    void OnMouseDown()
    {
        if (readyToPickUp)
        {
            InventoryManager inventory = FindAnyObjectByType<InventoryManager>();
            if (inventory != null)
            {
                inventory.AddItem(itemIcon);
                Destroy(gameObject);
            }

            if (switchScenesAfterPickup)
            {
                textBoxManager.ShowMessages(messagePickup, sceneDestination);
            }
            else
            {
                textBoxManager.ShowMessages(messagePickup);
            }
        }
        else
        {
            textBoxManager.ShowMessages(messageCannotPickup);
        }
    }
}