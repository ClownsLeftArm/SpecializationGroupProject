using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEditor;

public class GearRatingAndRecomendation : MonoBehaviour
{
    public int TemporaryInt;

    public List<Item> EquipedItemList = new List<Item>();
    public List<Item> LowestEquipedItem = new List<Item>();


    void Start()
    {
        
    }

    void Update()
    {
        
    }

    //Check if any slot doesnt have an item equiped in it
    public void CheckIfAnySlotEmpty()
    {

    }

    //if any equipment slot is not equiped, recoment best item from inventory for that slot, otherwise recomend to buy item
    public void CheckInventoryForItem()
    {
        
    }

    public void AffordItem()
    {

    }

    // check equiped items and gets out the lowest scoring item
    public void PickOutLowestGear()
    {
        TemporaryInt = int.MaxValue;
        LowestEquipedItem.Clear();

        for(int i = 0; i < EquipedItemList.Count; i++)
        {
            if(EquipedItemList[i].ItemScore < TemporaryInt)
            {
                LowestEquipedItem.Clear();
                TemporaryInt = EquipedItemList[i].ItemScore;
                LowestEquipedItem.Add(EquipedItemList[i]);
            }
            else if (EquipedItemList[i].ItemScore == TemporaryInt)
            {
                LowestEquipedItem.Add(EquipedItemList[i]);
            }
        }
        for(int i = 0; i < LowestEquipedItem.Count; i++)
        {
            print(LowestEquipedItem[i].ItemScore);
        }

    }
}
