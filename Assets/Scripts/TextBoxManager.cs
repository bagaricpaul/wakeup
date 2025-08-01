
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class TextBoxManager : MonoBehaviour
{
    public GameObject textBoxPanel;
    public TextMeshProUGUI textBoxText;
    public GameObject player;
    public string[] messages;
    
    private int currentMessageIndex = 0;
    private bool isActive = false;
    private bool firstFramePassed = false;
    private int cooldown = 0; // cooldown after textbox is closed before it can be opened again

    private string sceneDestination;
    private bool switchScenesAfterClose = false;

    private bool locked = false; // prevent advancing the textbox

    void Awake()
    {
        // Have to find canvas elements like this since they are inactive
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        foreach (GameObject go in allObjects)
        {
            if (go.CompareTag("TextBoxPanel") && go.scene.name == "DontDestroyOnLoad")
            {
                textBoxPanel = go;
            }

            if (go.CompareTag("TextBoxText") && go.scene.name == "DontDestroyOnLoad")
            {
                textBoxText = go.GetComponent<TextMeshProUGUI>();
            }
        }

        if (textBoxPanel == null)
            Debug.Log("TEXT BOX PANEL NULL");

        if (textBoxPanel == null)
            Debug.Log("TEXT BOX TEXT NULL");
    }

    void Update()
    {
        if (locked) {
            return;
        }

        if (textBoxPanel == null)
        {
            textBoxPanel = GameObject.FindGameObjectWithTag("TextBoxPanel");
        }

        if (firstFramePassed && isActive && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space)))
        {
            ShowNextMessage();
        }

        firstFramePassed = true;

        if (cooldown > 0)
        {
            cooldown--;
        }
    }

    public void ShowMessages(string[] newMessages, string scene)
    {
        if (scene != null || scene != "")
        {
            sceneDestination = scene;
            switchScenesAfterClose = true;
        }

        ShowMessages(newMessages);
    }

    public void ShowMessages(string[] newMessages)
    {
        if (isActive)
        {
            Debug.Log("Textbox already active.");
            return;
        }
        
        if (cooldown > 0)
            return;

        firstFramePassed = false;
        messages = newMessages;
        currentMessageIndex = 0;
        textBoxPanel.SetActive(true);
        textBoxText.text = messages[currentMessageIndex];
        isActive = true;

        player.GetComponent<PlayerController>().enabled = false;
    }

    public void ShowMessagesPermanent(string[] newMessages)
    {
        locked = true;
        ShowMessages(newMessages);
    }

    void ShowNextMessage()
    {
        firstFramePassed = false;
        currentMessageIndex++;
        if (currentMessageIndex < messages.Length)
        {
            textBoxText.text = messages[currentMessageIndex];
        }
        else
        {
            CloseTextBox();
        }
    }

    void CloseTextBox()
    {
        if (switchScenesAfterClose)
        {
            SceneManager.LoadScene(sceneDestination);
        }

        textBoxPanel.SetActive(false);
        isActive = false;

        player.GetComponent<PlayerController>().enabled = true;

        cooldown = 5;
    }
}