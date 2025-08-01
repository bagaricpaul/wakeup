using UnityEngine;
using UnityEngine.UI;

// Set the key to be able to be picked up after the box is finished moving (because it lands on the pressure plate that opens the grate)
public class KeyActiveListener : MonoBehaviour
{
    public GameObject box;

    public void Start()
    {
        // If the key is already in the inventory, no need to do anything
        HorizontalLayoutGroup inventory = GameObject.Find("InventoryContent").GetComponent<HorizontalLayoutGroup>();
        foreach (Transform child in inventory.transform)
        {
            string name = child.GetComponent<Image>().sprite.name;
            if (name == "key_0")
            {
                return;
            }
        }

        box.GetComponent<TriggerMove>().FinishedMoving += EnableKeyPickup;
    }

    public void EnableKeyPickup()
    {
        gameObject.GetComponent<ItemPickup>().readyToPickUp = true;
    }
}
