using UnityEngine;

public class ClickItem : MonoBehaviour
{
    void OnMouseDown()
    {
        TextBoxManager textbox = GameObject.FindAnyObjectByType<TextBoxManager>();

        string[] messages = null;

        string clockBase = "Clock Parts all_2";
        string clockBell = "Clock Parts all_4";
        string clockInsides = "Clock Parts all_5";
        string clockBaseBellStr = "clock_combos_0";
        string clockBaseInsidesStr = "clock_combos_2";
        string clockInsidesBellStr = "clock_combos_3";
        string clockComplete = "clock_complete_0";

        if (gameObject.name == "watering_can_0")
        {
            messages = new string[] { "Watering Can" };
        }

        if (gameObject.name == clockBase)
        {
            messages = new string[] { "Clock Base. Missing 2 other pieces." };
        }

        if (gameObject.name == clockBell)
        {
            messages = new string[] { "Clock Bell. Missing 2 other pieces." };
        }

        if (gameObject.name == clockInsides)
        {
            messages = new string[] { "Clock Insides. Missing 2 other pieces." };
        }

        if (gameObject.name == clockBaseBellStr)
        {
            messages = new string[] { "Clock Base with Bell. Missing 1 other piece." };
        }

        if (gameObject.name == clockBaseInsidesStr)
        {
            messages = new string[] { "Clock Base with Insides. Missing 1 other piece." };
        }

        if (gameObject.name == clockInsidesBellStr)
        {
            messages = new string[] { "Clock Bell with Insides. Missing 1 other piece." };
        }

        if (gameObject.name == clockComplete)
        {
            messages = new string[] { "The completed Clock! This belongs next to my bed!" };
        }

        if (gameObject.name == "scissors_0")
        {
            messages = new string[] { "Scissors. What could use some cutting?" };
        }

        if (gameObject.name == "key_0")
        {
            messages = new string[] { "A key to the chest." };
        }

        if (gameObject.name == "Fish finished_fish-head")
        {
            messages = new string[] { "Fish Head. Are there any bodies of water nearby?" };
        }

        if (gameObject.name == "Fish finished_fish-tail")
        {
            messages = new string[] { "Fish Tail. Are there any bodies of water nearby?" };
        }
        
        if (gameObject.name == "Fish finished_fin-1")
        {
            messages = new string[] { "Fish Fin. Are there any bodies of water nearby?" };
        }
        
        if (gameObject.name == "Clown parts_clown-shoes")
        {
            messages = new string[] { "Clown Shoes." };
        }
        
        if (gameObject.name == "Clown parts_clown-nose")
        {
            messages = new string[] { "Clown Nose." };
        }
        
        if (gameObject.name == "Clown parts_clown-wig")
        {
            messages = new string[] { "Clown Wig." };
        }

        if (gameObject.name == "Inside_C_window-tall-gray")
        {
            messages = new string[] { "Windows let you see through walls!" };
        }

        if (messages != null)
        {
            textbox.ShowMessages(messages);
        }
    }
}
