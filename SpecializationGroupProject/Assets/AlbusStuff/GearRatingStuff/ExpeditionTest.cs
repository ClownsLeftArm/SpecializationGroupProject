using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEditor;
using System.Reflection;
using System;

public class ExpeditionTest : MonoBehaviour
{

    private Inventory InvRef;

    public int TemporaryNumber;

    //list of GearBaseCode which is a scriptable object
    public List<GearBaseCode> GearList = new List<GearBaseCode>();
    public List<GearBaseCode> LowestRankGearList = new List<GearBaseCode>();

    void Awake()
    {
        //sets a reference to the inventory
        InvRef = FindAnyObjectByType<Inventory>();
    }

    void Start()
    {
        //just for testing, but loops 4 times to GearBaseCode to list
        for (int i = 0;  i < 20; i++)
        {
            ScriptableObject gearCode = ScriptableObject.CreateInstance(typeof(GearBaseCode));

            GearBaseCode TheGear = (GearBaseCode)gearCode;

            GearList.Add(TheGear);
        }

        //loops through all Gear in the list and sets total stat value 
        for(int i = 0; i < GearList.Count; i++)
        {
            GearList[i].TotalStatValue = GearList[i].StrengthStat + GearList[i].MagicStat + GearList[i].DefensiveStat;
        }
    }

    public void SortEquipedGear()
    {
        for(int i = 0;i < InvRef.equipmentSlots.Length; i++)
        {
            if (InvRef.inventorySlots[i].slottedItem != null)
            {

            }
        }
    }

    public void NewGearSorter()
    {
        InvRef = FindAnyObjectByType<Inventory>();
        ClearConsole();

        for (int i = 0; i < InvRef.inventorySlots.Length; i++)
        {
            if(InvRef.inventorySlots[i].slottedItem != null)
            {
                print("Item:" + InvRef.inventorySlots[i].slottedItem.myItem.name + "   Points:" + InvRef.inventorySlots[i].slottedItem.myItem.ItemScore);
            }
        }

    }

    //Just clears the console log, to make it easier for me to use.
    public void ClearConsole()
    {
        System.Reflection.Assembly assembly = System.Reflection.Assembly.GetAssembly(typeof(UnityEditor.SceneView));

        System.Type type = assembly.GetType("UnityEditor.LogEntries");
        System.Reflection.MethodInfo method = type.GetMethod("Clear");
        method.Invoke(new object(), null);
    }

    public void SortGear()
    {
        ClearConsole();

        LowestRankGearList.Clear();
        TemporaryNumber = int.MaxValue;

        for (int i = 0; i < GearList.Count; i++)
        {
            if (GearList[i].TotalStatValue == TemporaryNumber)
            {
                LowestRankGearList.Add(GearList[i]);
            }
        
            if (GearList[i].TotalStatValue < TemporaryNumber)
            {
                LowestRankGearList.Clear();
                LowestRankGearList.Add(GearList[i]);
                TemporaryNumber = GearList[i].TotalStatValue;
            } 

            
            //print("GearValue:" + GearList[i].TotalStatValue + "Item:" + i);
        }
        for(int i = 0;i < LowestRankGearList.Count; i++)
        {
            print(LowestRankGearList[i].TotalStatValue);
        }
    }

    public void ResetButton()
    {
        GearList.Clear();
        //just for testing, but loops 20 times to GearBaseCode to list
        for (int i = 0; i < 20; i++)
        {
            ScriptableObject gearCode = ScriptableObject.CreateInstance(typeof(GearBaseCode));

            GearBaseCode TheGear = (GearBaseCode)gearCode;

            GearList.Add(TheGear);
        }

        //loops through all Gear in the list and sets total stat value 
        for (int i = 0; i < GearList.Count; i++)
        {
            GearList[i].TotalStatValue = GearList[i].StrengthStat + GearList[i].MagicStat + GearList[i].DefensiveStat;
        }
    }
}
