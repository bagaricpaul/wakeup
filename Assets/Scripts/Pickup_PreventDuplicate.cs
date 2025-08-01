using UnityEngine;
using UnityEngine.UI;

// On the start of a scene, destroy all pickups that you already have
public class Pickup_PreventDuplicate : MonoBehaviour
{
    public string[] inventoryItemNames;

    public void Start()
    {
        HorizontalLayoutGroup inventory = GameObject.Find("InventoryContent").GetComponent<HorizontalLayoutGroup>();

        foreach (Transform child in inventory.transform)
        {

            string name = child.GetComponent<Image>().sprite.name;

            foreach (string inventoryItemName in inventoryItemNames)
            {
                if (name == inventoryItemName)
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}
