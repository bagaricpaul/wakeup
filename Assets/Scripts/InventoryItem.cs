using Unity.VisualScripting;
using UnityEngine;

// Goal: Use an array of these to represent items instead of just reading from the canvas every time
public class InventoryItem
{
    public string Name { get; }
    public Sprite Icon { get; }

    public InventoryItem(string name, Sprite icon)
    {
        Name = name;
        Icon = icon;
    }
}
