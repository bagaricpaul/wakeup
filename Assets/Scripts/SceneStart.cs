using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneStart : MonoBehaviour
{
    public bool inventoryActive;
    public bool textBoxActive;

    public TextBoxManager textBoxManager;
    public string[] messages;
    public bool startWithMessage = false; // Should the scene start with a message?
    public bool onlyOnFirstVisit = false; // Should the message only happen on the first time visiting the scene?

    public Transform[] playerStartPosition;
    public string[] prevScene; // If the previous scene matches one of the scenes in this list, the same index of playerStartPosition is used to position the player.
    public GameObject player;
    public GameManager gameManager;

    public bool resetGame = false;

    public void Start()
    {
        // Reset the game. Only used on the title screen.
        if (resetGame)
        {
            gameManager.ResetGame();
            return;
        }

        GameObject inventoryPanel = GameObject.Find("InventoryPanel"),
                inventoryFrame = GameObject.Find("InventoryFrame"),
                textBoxPanel = GameObject.Find("TextBoxPanel");


        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        foreach (GameObject go in allObjects)
        {
            if (go.name == "InventoryPanel" && go.scene.name == "DontDestroyOnLoad")
            {
                inventoryPanel = go;
            }

            if (go.name == "InventoryFrame" && go.scene.name == "DontDestroyOnLoad")
            {
                inventoryFrame = go;
            }

            if (go.name == "TextBoxPanel" && go.scene.name == "DontDestroyOnLoad")
            {
                textBoxPanel = go;
            }
        }

        // Each scene defines whether it wants the inventory or textbox. Set them all based on the scene's requirements.
        if (inventoryPanel == null) Debug.Log("inventoryPanel NULL"); else inventoryPanel.SetActive(inventoryActive);
        if (inventoryFrame == null) Debug.Log("inventoryFrame NULL"); else inventoryFrame.SetActive(inventoryActive);
        if (textBoxPanel == null) Debug.Log("textBoxPanel NULL"); else textBoxPanel.SetActive(textBoxActive);

        GameManager.enteredScene[SceneManager.GetActiveScene().name] += 1;

        // If the scene has different start positions, move the player based on which scene they came from
        if (playerStartPosition != null && prevScene != null && player != null)
        {
            for (int i = 0; i < prevScene.Length; i++)
            {
                if (i >= playerStartPosition.Length)
                {
                    return;
                }

                string scene = prevScene[i];

                if (scene == GameManager.prevScene)
                {
                    player.transform.position = playerStartPosition[i].position;
                }
            }
        }

        // Display a message on the start of the scene if one is provided
        if (startWithMessage && textBoxManager != null && messages != null)
        {
            if (onlyOnFirstVisit)
            {
                if (GameManager.enteredScene[SceneManager.GetActiveScene().name] == 1)
                {
                    textBoxManager.ShowMessages(messages);
                }
            }
            else
            {
                textBoxManager.ShowMessages(messages);
            }
        }
    }
}
