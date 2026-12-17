using UnityEngine;

[CreateAssetMenu(fileName = "FurnitureItem", menuName = "Scriptable Objects/FurnitureItem")]
public class FurnitureItem : Item
{
    [SerializeField] public int furnitureCost;
}
