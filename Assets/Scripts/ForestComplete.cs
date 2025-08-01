using UnityEngine;
using UnityEngine.UI;

// Used whenever entering the OutsideHouse scene to change the sapling and YoungerSelf if the forest has already been completed
public class ForestComplete : MonoBehaviour
{
    public GameObject sapling;
    public GameObject youngerSelf;

    public string[] newSaplingMessages;
    public string[] newYoungerSelfMessages;

    public void Start()
    {
        string clockInsides = "Clock Parts all_5";
        string clockBaseInsidesStr = "clock_combos_2";
        string clockInsidesBellStr = "clock_combos_3";
        string clockComplete = "clock_complete_0";

        HorizontalLayoutGroup inventory = GameObject.Find("InventoryContent").GetComponent<HorizontalLayoutGroup>();

        foreach (Transform child in inventory.transform)
        {
            string name = child.GetComponent<Image>().sprite.name;
            if (name == clockInsides || name == clockBaseInsidesStr || name == clockInsidesBellStr || name == clockComplete)
            {
                sapling.GetComponent<WaterSproutHandler>().done = true;
                sapling.GetComponent<ClickTextBox>().messages = newSaplingMessages;

                youngerSelf.GetComponent<InteractionTrigger>().messageLines = newYoungerSelfMessages;
            }
        }
    }
}
