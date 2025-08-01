using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public GameObject inventoryItemPrefab;
    public Transform contentPanel;
    public Canvas canvas;

    void Awake()
    {
        canvas = FindAnyObjectByType<Canvas>();
        contentPanel = GameObject.Find("InventoryContent").transform;
    }

    public void AddItem(Sprite icon)
    {
        GameObject newItem = Instantiate(inventoryItemPrefab);
        newItem.GetComponent<DraggableItem>().canvas = FindAnyObjectByType<Canvas>();
        
        newItem.transform.SetParent(contentPanel, false); 
        newItem.transform.SetSiblingIndex(0); // Make sure the item is added to the left edge
        newItem.name = icon.name;
        Debug.Log("Added to inventory: " + icon.name);

        Image itemImage = newItem.GetComponent<Image>();
        if (itemImage != null)
        {
            itemImage.sprite = icon;
        }
    }
}