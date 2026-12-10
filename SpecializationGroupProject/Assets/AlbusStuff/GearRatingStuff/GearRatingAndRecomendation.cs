using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEditor;
using UI;

public class GearRatingAndRecomendation : MonoBehaviour
{
    private Inventory InvRef;

    private int TemporaryNumber;

    private Item ItemRef;
    private Item LowestEquipedItem;
    

    private List<Item> EquipedItemList = new List<Item>();
    private List<Item> InventoryItemList = new List<Item>();
    private List<Item> StoreItemList = new List<Item>();
    private List<InventorySlot> UnequipedGearSlotList = new List<InventorySlot>();
    private List<InventorySlot> EquipedGearSlotList = new List<InventorySlot>();


    public void Awake()
    {
       
    }

    void Start()
    {
        //sets a reference to the inventory
        InvRef = FindAnyObjectByType<Inventory>();
    }

    void Update()
    {
        
    }

    public void MainGearRecomendFunction()
    {
        ClearConsole();

        SortInventoryInToList();

        CheckEquipmentSlots();


    }

    //ads items from inventory to a list
    public void SortInventoryInToList()
    {
        for (int i = 0; i < InvRef.inventorySlots.Length; i++)
        {
            if(InvRef.inventorySlots[i].slottedItem != null)
            {
                InventoryItemList.Add(InvRef.inventorySlots[i].slottedItem.myItem);
            }
        }
    }

    //Sorts equiped and unequiped Equipment slots in to two lists.
    public void CheckEquipmentSlots()
    {
        UnequipedGearSlotList.Clear();

        EquipedGearSlotList.Clear();

        for (int i = 0; i < InvRef.equipmentSlots.Length; i++)
        {
            if (InvRef.equipmentSlots[i].slottedItem == null)
            {
                UnequipedGearSlotList.Add(InvRef.equipmentSlots[i]);
            }

            if (InvRef.equipmentSlots[i].slottedItem != null)
            {
                EquipedGearSlotList.Add(InvRef.equipmentSlots[i]);
            }
        }

        print("Equiped count: " + EquipedGearSlotList.Count);
        print("Unequiped count: " + UnequipedGearSlotList.Count);

        //If there is an unequiped equipment slot, recomend something to equip there from inventory
        if(UnequipedGearSlotList.Count > 0)
        {
            CheckInventoryForUnequipedSlot();
        }

        if (EquipedGearSlotList.Count > 0)
        {
            CheckInventoryForEquipedSlot();
        }
    }

    //if any equipment slot is not equiped, recoment best item from inventory for that slot, otherwise recomend to buy item
    public void CheckInventoryForUnequipedSlot()
    {
        
        Item TempItem;
        //loops through list of empty equipment slots
        for(int i = 0; i < UnequipedGearSlotList.Count; i++)
        {
            //Checks if Inventory has an item it can Equip
            TempItem = PickOutHighestInvGear(UnequipedGearSlotList[i]);
            if (TempItem != null)
            {
                print("Item: " + TempItem.name + "Score: " + TempItem.ItemScore);
                break;
            }
            else if(TempItem == null)
            {
                RecomendItemFromStore();
                break;
            }
        }
    }

    //checks inventory items and gets out highest gear of type
    public Item PickOutHighestInvGear(InventorySlot SlotWithItemType)
    {
        TemporaryNumber = int.MinValue;
        ItemRef = null;

        //looks through all inventory items
        for(int i = 0; i < InventoryItemList.Count; i++)
        {
            //checks if it has the same item type (Head, Chest, Legs or Weapon)
            if (InventoryItemList[i].slotTag == SlotWithItemType.slotTag)
            {
                //checks if that items ItemScore is higher than previous
                if (InventoryItemList[i].ItemScore > TemporaryNumber)
                {
                    ItemRef = InventoryItemList[i];
                    TemporaryNumber = InventoryItemList[i].ItemScore;
                }
            }
        }

        //returns highest ranked item of that type, or null if there isnt any
        return ItemRef;
    }

    public void RecomendItemFromStore()
    {

    }

    // check equiped items and gets out the lowest scoring item
    public void PickOutLowestEquipedGear()
    {
        TemporaryNumber = int.MaxValue;
        LowestEquipedItem = null;

        for (int i = 0; EquipedGearSlotList.Count > 0; i++)
        {

        }

    }

    //Checks if there are better items to equip than the current equiped items.
    public void CheckInventoryForEquipedSlot()
    {

    }


   

    //function to clear the console log
    public void ClearConsole()
    {
        System.Reflection.Assembly assembly = System.Reflection.Assembly.GetAssembly(typeof(UnityEditor.SceneView));

        System.Type type = assembly.GetType("UnityEditor.LogEntries");
        System.Reflection.MethodInfo method = type.GetMethod("Clear");
        method.Invoke(new object(), null);
    }
}
