using UnityEngine;

// Show a message when clicked
public class ClickTextBox : MonoBehaviour
{
    public TextBoxManager textBoxManager;
    public string[] messages;

    void OnMouseDown()
    {
        textBoxManager.ShowMessages(messages);
    }
}
