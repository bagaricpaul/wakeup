using UnityEngine;
using UnityEngine.SceneManagement;

// Keeps the main canvas (inventory, textbox, buttons) active throughout the game
public class PersistentCanvas : MonoBehaviour
{
    private static PersistentCanvas instance;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject); // Destroy duplicates
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void DestroyCanvas()
    {
        instance = null;
        Destroy(gameObject);
    }

}