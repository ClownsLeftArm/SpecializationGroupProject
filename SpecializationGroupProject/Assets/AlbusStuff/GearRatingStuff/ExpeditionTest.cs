using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEditor;
using System.Reflection;

public class ExpeditionTest : MonoBehaviour
{

    public int TemporaryNumber;

    //list of GearBaseCode which is a scriptable object
    public List<GearBaseCode> GearList = new List<GearBaseCode>();
    public List<GearBaseCode> LowestRankGearList = new List<GearBaseCode>();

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

    
    public void ButtonStuff()
    {
        Debug.ClearDeveloperConsole();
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
        //just for testing, but loops 4 times to GearBaseCode to list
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
