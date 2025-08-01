using UnityEngine;
using UnityEngine.UI;

// In OutsideHouse, set the pond to have different messages based on how many fish pieces the player has, and only send to PondScene if they have all 3
public class PondEntrance : MonoBehaviour
{
    public GameObject pondSceneSwapper;

    public string[] messageSomeFishParts;
    public string[] messageAllFishParts;

    void Start()
    {
        HorizontalLayoutGroup inventory = GameObject.Find("InventoryContent").GetComponent<HorizontalLayoutGroup>();

        bool haveHead = false, haveFin = false, haveTail = false;
        foreach (Transform child in inventory.transform)
        {
            string name = child.GetComponent<Image>().sprite.name;
            if (name == "Fish finished_fish-head")
            {
                haveHead = true;
            }

            if (name == "Fish finished_fin-1")
            {
                haveFin = true;
            }

            if (name == "Fish finished_fish-tail")
            {
                haveTail = true;
            }
        }

        if (haveHead && haveFin && haveTail)
        {
            pondSceneSwapper.GetComponent<SceneSwapper>().disabled = false;
            GetComponent<ClickTextBox>().messages = messageAllFishParts;
        }
        else if (haveHead || haveFin || haveTail)
        {
            pondSceneSwapper.GetComponent<SceneSwapper>().disabled = true;
            GetComponent<ClickTextBox>().messages = messageSomeFishParts;
        }
        else
        {
            pondSceneSwapper.GetComponent<SceneSwapper>().disabled = true;
        }
    }

}
