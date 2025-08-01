using UnityEngine;
using UnityEngine.UI;
using System.Collections;

// Used by the "Exit Game" button next to the inventory
public class ExitApplication : MonoBehaviour
{
	public Button yourButton;
	void Start()
	{
		Button btn = yourButton.GetComponent<Button>();
		btn.onClick.AddListener(TaskOnClick);
	}

	void TaskOnClick()
	{
		Debug.Log("Quit");
		Application.Quit();
	}
}