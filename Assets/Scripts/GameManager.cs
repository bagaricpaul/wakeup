using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;

    // Always keep track of which scene was the previous one (used for things like player start position)
    public static string prevScene;
    public static string currScene;

    // Keep track of how many times each scene has been entered (Currently only used for textboxes that only appear on first time entering a scene)
    public static Dictionary<string, int> enteredScene;

    void Awake()
    {
        if (currScene != null)
        {
            prevScene = currScene;
        }
        currScene = SceneManager.GetActiveScene().name;

        if (enteredScene == null)
        {
            enteredScene = new Dictionary<string, int>();
            enteredScene.Add("Title Card", 0);
            enteredScene.Add("insideHouse", 0);
            enteredScene.Add("OutsideHouse", 0);
            enteredScene.Add("ForestPuzzle", 0);
            enteredScene.Add("ClownPuzzle", 0);
            enteredScene.Add("PondPuzzle", 0);
            enteredScene.Add("EndCutScene", 0);
        }

        if (instance != null && instance != this)
        {
            Destroy(gameObject); // Destroy duplicates
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Reset all data related to the current playthrough and start fresh
    public void ResetGame()
    {
        PersistentCanvas canvas = FindAnyObjectByType<PersistentCanvas>();
        if (canvas != null)
        {
            canvas.DestroyCanvas();
        }

        prevScene = null;
        currScene = null;
        enteredScene = null;
    }
}
