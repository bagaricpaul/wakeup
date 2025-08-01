using UnityEngine;
using UnityEngine.EventSystems;

public interface IItemDropTarget
{
    public void OnItemDropped(PointerEventData eventData);
}