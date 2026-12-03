using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEditor;

public class StoreButtonBehaviour : MonoBehaviour
{
    [SerializeField] GameObject StorePanel;
    [SerializeField] GameObject WeaponList;
    [SerializeField] GameObject HelmetList;
    [SerializeField] GameObject ChestplateList;
    [SerializeField] GameObject BootList;


    public void OpenStoreFunction()
    {
        StorePanel.SetActive(true);
    }

    public void CloseStoreFunction()
    {
        StorePanel.SetActive(false);
    }

    public void OpenWeaponsFunction()
    {
        WeaponList.SetActive(true);
        HelmetList.SetActive(false);
        ChestplateList.SetActive(false);
        BootList.SetActive(false);
    }
    public void OpenHelmetFunction()
    {
        WeaponList.SetActive(false);
        HelmetList.SetActive(true);
        ChestplateList.SetActive(false);
        BootList.SetActive(false);
    }
    public void OpenChestplateFunction()
    {
        WeaponList.SetActive(false);
        HelmetList.SetActive(false);
        ChestplateList.SetActive(true);
        BootList.SetActive(false);
    }
    public void OpenLeggingsFunction()
    {
        WeaponList.SetActive(false);
        HelmetList.SetActive(false);
        ChestplateList.SetActive(false);
        BootList.SetActive(true);
    }
}
