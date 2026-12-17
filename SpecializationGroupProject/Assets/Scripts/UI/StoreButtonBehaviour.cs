using TMPro;
using UnityEngine;

public class StoreButtonBehaviour : MonoBehaviour
{
    [SerializeField] GameObject StorePanel;
    [SerializeField] GameObject WeaponsPanel;
    [SerializeField] GameObject HelmetPanel;
    [SerializeField] GameObject ChestplatePanel;
    [SerializeField] GameObject LeggingsPanel;
    [SerializeField] GameObject InventoryPanel;
    [SerializeField] GameObject EfurniturePanel;
    [SerializeField] GameObject TfurniturePanel;
    [SerializeField] GameObject HfurniturePanel;
    [SerializeField] TMP_Text GoldText;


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

    public void OpenEFurnitureTab()
    {
        EfurniturePanel.SetActive(true);
        HfurniturePanel.SetActive(false);
        TfurniturePanel.SetActive(false);
    }
    
    public void OpenTFurnitureTab()
    {
        TfurniturePanel.SetActive(true);
        HfurniturePanel.SetActive(false);
        EfurniturePanel.SetActive(false);
    }
    
    public void OpenHFurnitureTab()
    {
        HfurniturePanel.SetActive(true);
        TfurniturePanel.SetActive(false);
        EfurniturePanel.SetActive(false);
    }
    
    
    
    public void SellItem()
    {
        GoldDisplayCode goldTextRef = GoldText.GetComponent<GoldDisplayCode>();
        if(Inventory.heldItem == null) return;
        Item soldItem = Inventory.heldItem.myItem;
        
        Inventory.gold += soldItem.Cost;
        Inventory.heldItem.currentSlot.slottedItem = null;
        Destroy(Inventory.heldItem.gameObject);
        goldTextRef.UpdateGoldAmount();
        //Inventory.heldItem.currentSlot = null;
        //Inventory.heldItem = null;
    }
}
