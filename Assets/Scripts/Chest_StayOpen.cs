using UnityEngine;
using UnityEngine.UI;

// After completing the Pond Puzzle, if you re-enter the scene, this class makes sure the chest is open (also the grate)
public class Chest_StayOpen : MonoBehaviour
{
    public string inventoryItemName;
    public Sprite openedChest;
    public GameObject grate;

    public void Start()
    {
        // Chest (Make it open and not react to key if you already did the puzzle and have the clock base)
        HorizontalLayoutGroup inventory = GameObject.Find("InventoryContent").GetComponent<HorizontalLayoutGroup>();

        foreach (Transform child in inventory.transform)
        {
            string name = child.GetComponent<Image>().sprite.name;
            if (name == inventoryItemName || name == "clock_combos_0" || name == "clock_combos_2" || name == "clock_complete_0")
            {
                GetComponent<Animator>().enabled = false;
                GetComponent<SpriteRenderer>().sprite = openedChest;
                GetComponent<KeyOnChest>().alreadyDone = true;
                GetComponent<ClickTextBox>().messages = new string[] { "How did a piece of my clock get in there in the first place? " };
            }
        }

        // Grate (Set its message in case you already have the key)
        foreach (Transform child in inventory.transform)
        {
            string name = child.GetComponent<Image>().sprite.name;
            if (name == "key_0")
            {
                grate.GetComponent<ClickTextBox>().messages = new string[] { " No more keys! " };
            }
        }
    }
}