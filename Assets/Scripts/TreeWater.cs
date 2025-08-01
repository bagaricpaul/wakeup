using UnityEngine;
using UnityEngine.EventSystems;

// Used to test drag and drop in the test scene (TextBoxScene)
public class WaterTreeHandler : MonoBehaviour, IDropHandler, IItemDropTarget
{
    public GameObject bigTree;

    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedItem = eventData.pointerDrag;
        if (droppedItem != null)
        {
            Debug.Log("Item dropped on: " + gameObject.name);

            gameObject.SetActive(false);
            bigTree.SetActive(true);
        }
    }

    public void OnItemDropped(PointerEventData eventData)
    {
        GameObject droppedItem = eventData.pointerDrag;
        if (droppedItem != null)
        {
            Debug.Log("Item dropped on: " + gameObject.name);

            if (droppedItem.name == "watering_can_0")
            {
                gameObject.SetActive(false);
                bigTree.SetActive(true);
            }
        }
    }
}