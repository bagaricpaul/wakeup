using UnityEngine;

// Trigger a message when a player enters a defined area
public class TextBoxTrigger : MonoBehaviour
{
    public TextBoxManager textBoxManager;
    public string[] messageLines;
    public bool permanent = false;
    public bool triggerOnlyOnce = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (permanent)
        {
            textBoxManager.ShowMessagesPermanent(messageLines);
        }
        else
        {
            textBoxManager.ShowMessages(messageLines);
        }

        if (triggerOnlyOnce)
        {
            Destroy(gameObject);
        }
    }
}
