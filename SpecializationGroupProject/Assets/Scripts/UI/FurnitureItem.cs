using UnityEngine;

[CreateAssetMenu(fileName = "FurnitureItem", menuName = "Scriptable Objects/FurnitureItem")]
public class FurnitureItem : Item
{
    public Sprite furnitureSprite;
    public SlotTag furnitureSlotTag;
    [SerializeField] private ActionData actionData;
    [SerializeField] public int furnitureCost;
}
