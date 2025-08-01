using UnityEngine;
using UnityEngine.UI;

// At the start of a scene, make sure NPCs don't give you items if they already gave you their item
public class ItemNPC_PreventDuplicate : MonoBehaviour
{
    public string inventoryItemName;

    public void Start()
    {
        HorizontalLayoutGroup inventory = GameObject.Find("InventoryContent").GetComponent<HorizontalLayoutGroup>();

        foreach (Transform child in inventory.transform)
        {
            string name = child.GetComponent<Image>().sprite.name;
            if (name == inventoryItemName)
            {
                InteractionTrigger npc = GetComponent<InteractionTrigger>();
                npc.StopGivingItem();
            }
        }
    }
}
