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
    [SerializeField] GameObject WeaponsPanel;
    [SerializeField] GameObject HelmetPanel;
    [SerializeField] GameObject ChestplatePanel;
    [SerializeField] GameObject LeggingsPanel;
    [SerializeField] GameObject InventoryPanel;


    public void OpenStoreFunction()
    {
        StorePanel.SetActive(true);
        InventoryPanel.SetActive(true);
    }

    public void CloseStoreFunction()
    {
        StorePanel.SetActive(false);
        InventoryPanel.SetActive(false);
    }

    public void OpenWeaponsFunction()
    {
        WeaponsPanel.SetActive(true);
        HelmetPanel.SetActive(false);
        ChestplatePanel.SetActive(false);
        LeggingsPanel.SetActive(false);
    }
    public void OpenHelmetFunction()
    {
        WeaponsPanel.SetActive(false);
        HelmetPanel.SetActive(true);
        ChestplatePanel.SetActive(false);
        LeggingsPanel.SetActive(false);
    }
    public void OpenChestplateFunction()
    {
        WeaponsPanel.SetActive(false);
        HelmetPanel.SetActive(false);
        ChestplatePanel.SetActive(true);
        LeggingsPanel.SetActive(false);
    }
    public void OpenLeggingsFunction()
    {
        WeaponsPanel.SetActive(false);
        HelmetPanel.SetActive(false);
        ChestplatePanel.SetActive(false);
        LeggingsPanel.SetActive(true);
    }
}
