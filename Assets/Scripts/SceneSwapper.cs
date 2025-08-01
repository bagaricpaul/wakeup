using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// SceneSwappers move the player to another scene when the player moves into them
public class SceneSwapper : MonoBehaviour
{
#pragma warning disable 0649 //private variables
    [SerializeField] private string sceneName;
#pragma warning restore 0649

    public bool disabled = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (disabled)
            return;

        if (!collision.CompareTag("Player"))
            return;

        SceneManager.LoadScene(sceneName);
    }
}
