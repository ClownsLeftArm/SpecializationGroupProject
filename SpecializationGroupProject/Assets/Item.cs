using UnityEngine;

public enum SlotTag{None, Head, Chest, Legs, Feet} //Defines different equipment slots
[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]
public class Item : ScriptableObject
{
    public Sprite itemSprite;
    public SlotTag slotTag;
    [SerializeField] int ItemScore;
    [SerializeField] int Strength;
    
    public GameObject prefab;
}
