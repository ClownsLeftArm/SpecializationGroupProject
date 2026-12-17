using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

public class FurnitureStoreItem : MonoBehaviour
{
    //store stuff
    [SerializeField] public FurnitureItem FurnitureToBuy;
    [SerializeField] public TextMeshProUGUI ItemName;
    [SerializeField] public Image ItemImage;
    [SerializeField] TextMeshProUGUI ItemStatsText;
    [SerializeField] public TextMeshProUGUI ItemCostText;

    public SlotTag ItemSlotTag;

    private Inventory inventoryRef;
    //inventory stuff
    InventorySlot[] emptySlots = new InventorySlot[24];
    [SerializeField] InventoryItem itemPrefab;

    private string StatText;

    private void OnEnable()
    {
        ItemSlotTag = FurnitureToBuy.slotTag;
    }

    private void Start()
    {
        StatText = "Physical: " + FurnitureToBuy.Physical + "\n" + "Magical: " + FurnitureToBuy.Magic + "\n" + "Defence: " + FurnitureToBuy.Defence;
        inventoryRef = FindAnyObjectByType<Inventory>();
        
        for (int i = 0; i < emptySlots.Length; i++)
        {
            InventorySlot emptySlot = inventoryRef.inventorySlots[i];
            emptySlots[i] = emptySlot;
        }
        
        ItemImage.sprite = FurnitureToBuy.itemSprite;
        ItemName.text = FurnitureToBuy.name;
        ItemCostText.text = FurnitureToBuy.Cost + " Gold";
    }

    public virtual void BuyItemFunction()
    {   
        GoldDisplayCode goldDisplayRef = FindAnyObjectByType<GoldDisplayCode>();
        if(Inventory.gold >= FurnitureToBuy.Cost)
        {
            Inventory.gold -= FurnitureToBuy.Cost;
            for (int i = 0; i < emptySlots.Length; i++)
            {
                if (emptySlots[i].slottedItem == null)
                {
                    Instantiate(itemPrefab, emptySlots[i].transform).Initialize(FurnitureToBuy, emptySlots[i]);
                    break;
                }
            }
        }
        goldDisplayRef.UpdateGoldAmount();
    }
}

