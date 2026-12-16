using UnityEngine;

public enum SlotTag{None, Head, Chest, Legs, Weapon, Efurniture, Hfurniture, Tfurniture} //Defines different equipment slots
[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]
public class Item : ScriptableObject
{
    public Sprite itemSprite;
    public SlotTag slotTag;
    public int ItemScore;
    [SerializeField] public int Physical;
    [SerializeField] public int Magic;
    [SerializeField] public int Defence;
    [SerializeField] public int Cost;
    [SerializeField] public GameObject furniturePrefab;
    
    public GameObject prefab;

    void OnEnable()
    {
        ItemScore = (Physical * 12) + (Magic * 12) + (Defence * 12);
    }


}
