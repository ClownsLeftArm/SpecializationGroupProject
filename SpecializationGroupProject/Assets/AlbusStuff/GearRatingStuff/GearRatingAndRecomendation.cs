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

    public int TemporaryNumber;

    public Item ItemRef;

    public List<Item> EquipedItemList = new List<Item>();
    public List<Item> InventoryItemList = new List<Item>();
    public List<Item> LowestEquipedItem = new List<Item>();
    public List<Item> StoreItemList = new List<Item>();
    public List<InventorySlot> UnequipedGearSlotList = new List<InventorySlot>();
    
    

    public void Awake()
    {
        //sets a reference to the inventory
        InvRef = FindAnyObjectByType<Inventory>();
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void MainGearRecomendFunction()
    {
        CheckEquipmentSlots();


    }

    //Check if any slot doesnt have an item equiped in it
    public void CheckEquipmentSlots()
    {
        UnequipedGearSlotList.Clear();
        for (int i = 0; i < InvRef.equipmentSlots.Length; i++)
        {
            if (InvRef.equipmentSlots[i].slottedItem != null)
            {
                UnequipedGearSlotList.Add(InvRef.equipmentSlots[i]);
            }
        }

        //If there is an unequiped equipment slot, recomend something to equip there from inventory
        if(UnequipedGearSlotList.Count > 0)
        {
            CheckInventoryForItem();
        }
    }

    //if any equipment slot is not equiped, recoment best item from inventory for that slot, otherwise recomend to buy item
    public void CheckInventoryForItem()
    {
        ClearConsole();
        Item TempItem;
        //loops through list of empty equipment slots
        for(int i = 0; i < UnequipedGearSlotList.Count; i++)
        {
            TempItem = PickOutHighestInvGear(UnequipedGearSlotList[i]);
            if (TempItem != null)
            {
                print("Item: " + TempItem.name + "Score: " + TempItem.ItemScore);
            }
        }
        
    }

    //checks inventory items and gets out highest gear of type
    public Item PickOutHighestInvGear(InventorySlot SlotWithItemType)
    {
        TemporaryNumber = int.MinValue;
        ItemRef = null;
        for(int i = 0; i < InvRef.inventorySlots.Length; i++)
        {
            //WHY YOU NO WORK, WHY GIVE ERROR
            if (InvRef.inventorySlots[i].slottedItem.myItem.slotTag == SlotWithItemType.slotTag)
            {
                if(InvRef.inventorySlots[i].slottedItem.myItem.ItemScore > TemporaryNumber)
                {
                    ItemRef = InvRef.inventorySlots[i].slottedItem.myItem;
                    TemporaryNumber = InvRef.inventorySlots[i].slottedItem.myItem.ItemScore;
                }
                
            }
        }

        return ItemRef;
    }

    // check equiped items and gets out the lowest scoring item
    public void PickOutLowestEquipedGear()
    {
        TemporaryNumber = int.MaxValue;
        LowestEquipedItem.Clear();

        for(int i = 0; i < EquipedItemList.Count; i++)
        {
            if(EquipedItemList[i].ItemScore < TemporaryNumber)
            {
                LowestEquipedItem.Clear();
                TemporaryNumber = EquipedItemList[i].ItemScore;
                LowestEquipedItem.Add(EquipedItemList[i]);
            }
            else if (EquipedItemList[i].ItemScore == TemporaryNumber)
            {
                LowestEquipedItem.Add(EquipedItemList[i]);
            }
        }
        for(int i = 0; i < LowestEquipedItem.Count; i++)
        {
            print(LowestEquipedItem[i].ItemScore);
        }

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
