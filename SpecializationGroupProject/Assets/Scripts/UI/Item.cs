using UnityEngine;

public enum SlotTag{None, Head, Chest, Legs, Weapon} //Defines different equipment slots
[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]
public class Item : ScriptableObject
{
    public Sprite itemSprite;
    public SlotTag slotTag;
    [SerializeField] public int ItemScore;
    [SerializeField] public int Physical;
    [SerializeField] public int Magic;
    [SerializeField] public int Defence;
    [SerializeField] public int Cost;
    
    public GameObject prefab;
}
