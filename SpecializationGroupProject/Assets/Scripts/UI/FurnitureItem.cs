using UnityEngine;

[CreateAssetMenu(fileName = "FurnitureItem", menuName = "Scriptable Objects/FurnitureItem")]
public class FurnitureItem : Item
{
    [SerializeField] private ActionData actionData;
    [SerializeField] public int furnitureCost;
}
