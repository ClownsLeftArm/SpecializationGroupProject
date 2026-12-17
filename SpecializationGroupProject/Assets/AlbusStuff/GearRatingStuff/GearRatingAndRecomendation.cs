using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random;
using System.Linq;
using UnityEditor;
using UI;

public class GearRatingAndRecomendation : MonoBehaviour
{
    
    [SerializeField] GameObject AdventureStore;

    private BattleSystem BatLogRef;
    private Inventory InvRef;

    private int TemporaryNumber;

    private StoreItem storeItem;

    private Item ItemRef;
    private Item LowestEquipedItem;

    private List<StoreItem> StoreItemList = new List<StoreItem>();

    private List<Item> EquipedItemList = new List<Item>();
    private List<Item> InventoryItemList = new List<Item>();

    private List<InventorySlot> UnequipedGearSlotList = new List<InventorySlot>();
    private List<InventorySlot> EquipedGearSlotList = new List<InventorySlot>();


    public void Awake()
    {
       
    }

    void Start()
    {
        //sets a reference to the inventory
        InvRef = FindAnyObjectByType<Inventory>(FindObjectsInactive.Include);
        BatLogRef = FindAnyObjectByType<BattleSystem>();
        

        //Adds all StoreItems to StoreItemList
        foreach(StoreItem storeItem in FindObjectsByType<StoreItem>(FindObjectsInactive.Include))
        {
            StoreItemList.Add (storeItem);
            print(storeItem.ItemToBuy.name);
        }
    }

    void Update()
    {
        
    }

    public void MainGearRecomendFunction()
    {
        //ClearConsole();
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
            //Checks if Inventory has an item it can Equip at that spot
            TempItem = PickOutHighestInvGear(UnequipedGearSlotList[i].slotTag);
            if (TempItem != null)
            {        
                BatLogRef.SendMessageToLog("Equip Item: " + TempItem.name + ". With Score: " + TempItem.ItemScore + ". At EmptySpot: " + TempItem.slotTag, Color.yellow);
                print("Equip Item: " + TempItem.name + ". With Score: " + TempItem.ItemScore + ". At EmptySpot: " + TempItem.slotTag);
            }
            else if(TempItem == null)
            {
                BatLogRef.SendMessageToLog("Slot: " + UnequipedGearSlotList[i].slotTag + " is empty, buy item: " + RecomendItemFromStore(UnequipedGearSlotList[i].slotTag, 0).name, Color.yellow);
                print("Slot: " + UnequipedGearSlotList[i].slotTag + " is empty, buy item: " + RecomendItemFromStore(UnequipedGearSlotList[i].slotTag,0).name);
                
            }
        }
    }

    //checks inventory items and gets out highest gear of type
    public Item PickOutHighestInvGear(SlotTag SlotTag)
    {
        TemporaryNumber = int.MinValue;
        ItemRef = null;

        //looks through all inventory items
        for(int i = 0; i < InventoryItemList.Count; i++)
        {
            //checks if it has the same item type (Head, Chest, Legs or Weapon)
            if (InventoryItemList[i].slotTag == SlotTag)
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

    //if there is no item from inventory to put in spot or replace, check if player can afford one from store to replace/add there
    public Item RecomendItemFromStore(SlotTag SlotTagToFocus, int ItemsScore)
    {
        Item TempStoreItem = null;

        for(int i = 0;i < StoreItemList.Count; i++)
        {
            if (StoreItemList[i].ItemToBuy.slotTag == SlotTagToFocus)
            {
                if (StoreItemList[i].ItemToBuy.ItemScore > ItemsScore)
                {
                    if(StoreItemList[i].ItemToBuy.Cost <= Inventory.gold)
                    {
                        if (TempStoreItem == null)
                        {
                            TempStoreItem = StoreItemList[i].ItemToBuy;
                        }
                        else if(TempStoreItem.ItemScore < StoreItemList[i].ItemToBuy.ItemScore)
                        {
                            TempStoreItem = StoreItemList[i].ItemToBuy;
                        }
                    }
                }
            }
        }

        return TempStoreItem;
    }

    // check equiped items and gets out the lowest scoring item
    public Item PickOutLowestEquipedGear()
    {
        TemporaryNumber = int.MaxValue;
        LowestEquipedItem = null;

        //looks through equiped items
        for (int i = 0; i < EquipedGearSlotList.Count; i++)
        {
            //replaces lowestEquipedItem with lowest ranked item, based on ItemScore
            if(EquipedGearSlotList[i].slottedItem.myItem.ItemScore < TemporaryNumber)
            {
                
                TemporaryNumber = EquipedGearSlotList[i].slottedItem.myItem.ItemScore;
                LowestEquipedItem = EquipedGearSlotList[i].slottedItem.myItem;
            }
        }

        return LowestEquipedItem;
    }

    //Checks if there are better items to equip than the current equiped items.
    public void CheckInventoryForEquipedSlot()
    {
        Item TempLowestEquiped;
        Item TempHighestInvOfType;

        //sets these 2 to Lowest ranked equiped item, and highest ranked inventory item with same tag
        

        for(int i = 0; i < EquipedGearSlotList.Count; i++)
        {
            TempLowestEquiped = EquipedGearSlotList[i].slottedItem.myItem;
            TempHighestInvOfType = PickOutHighestInvGear(TempLowestEquiped.slotTag);
            //if there is an item of same type in inventory
            if (TempHighestInvOfType != null)
            {
                //if that item in inventorys score is better than equiped item
                if (TempHighestInvOfType.ItemScore > TempLowestEquiped.ItemScore)
                {
                    print("Replace " + TempLowestEquiped + " With " + TempHighestInvOfType);
                    BatLogRef.SendMessageToLog("Replace " + TempLowestEquiped + " With " + TempHighestInvOfType + " Because that items score is higher than your equiped item", Color.yellow);
                }
                else if (TempHighestInvOfType.ItemScore < TempLowestEquiped.ItemScore)
                {
                    print("No item better than: " + TempLowestEquiped);
                    BatLogRef.SendMessageToLog("No item better than: " + TempLowestEquiped, Color.yellow);
                    //check if there is better item in store
                    if (RecomendItemFromStore(TempLowestEquiped.slotTag, TempLowestEquiped.ItemScore) != null)
                    {
                        print("Item: " + RecomendItemFromStore(TempLowestEquiped.slotTag, TempLowestEquiped.ItemScore) + " From store is better than" + TempLowestEquiped.name + " and you can afford it");
                        BatLogRef.SendMessageToLog("Item: " + RecomendItemFromStore(TempLowestEquiped.slotTag, TempLowestEquiped.ItemScore).name + " From store is better than " + TempLowestEquiped.name + "Cause its score is higher and you can afford it", Color.yellow);
                    }
                }
            }
            else
            {
                print("Nothing to replace: " + TempLowestEquiped + "with");
                BatLogRef.SendMessageToLog("Nothing to replace: " + TempLowestEquiped + "with", Color.yellow);
                //check if there is better item in store
                if (RecomendItemFromStore(TempLowestEquiped.slotTag, TempLowestEquiped.ItemScore) != null)
                {
                    print("Item: " + RecomendItemFromStore(TempLowestEquiped.slotTag, TempLowestEquiped.ItemScore) + " From store is better than" + TempLowestEquiped.name + " and you can afford it");
                    BatLogRef.SendMessageToLog("Item: " + RecomendItemFromStore(TempLowestEquiped.slotTag, TempLowestEquiped.ItemScore) + " From store is better than" + TempLowestEquiped.name + " and you can afford it", Color.yellow);

                }

            }
        }
    }

        

   

    //function to clear the console log
    // public void ClearConsole()
    // {
    //     System.Reflection.Assembly assembly = System.Reflection.Assembly.GetAssembly(typeof(UnityEditor.SceneView));
    //
    //     System.Type type = assembly.GetType("UnityEditor.LogEntries");
    //     System.Reflection.MethodInfo method = type.GetMethod("Clear");
    //     method.Invoke(new object(), null);
    // }
}
