using UnityEngine;
using UnityEngine.Rendering;


public enum SlotTag{None, Head, Chest, Legs, Weapon} //Defines different equipment slots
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
    
    public GameObject prefab;

    void OnEnable()
    {
        //ItemScore = TempPhys + TempMag + TempDef;
        ItemScore = (Physical * 12) + (Magic * 12) + (Defence * 12);
    }


}
