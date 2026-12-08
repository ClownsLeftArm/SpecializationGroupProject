using UnityEngine;

[CreateAssetMenu(fileName = "FurnitureItem", menuName = "Scriptable Objects/FurnitureItem")]
public class FurnitureItem : Item
{
    public Sprite itemSprite;
    public SlotTag slotTag;
    [SerializeField] private ActionData actionData;
    [SerializeField] public int Cost;
}
