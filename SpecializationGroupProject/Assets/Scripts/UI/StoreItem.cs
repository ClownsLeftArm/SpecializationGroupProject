using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

public class StoreItem : MonoBehaviour
{
    //store stuff
    [SerializeField] public Item ItemToBuy;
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
        ItemSlotTag = ItemToBuy.slotTag;
    }

    private void Start()
    {
        StatText = "Physical: " + ItemToBuy.Physical + "\n" + "Magical: " + ItemToBuy.Magic + "\n" + "Defence: " + ItemToBuy.Defence;
        inventoryRef = FindAnyObjectByType<Inventory>();
        
        for (int i = 0; i < emptySlots.Length; i++)
        {
            InventorySlot emptySlot = inventoryRef.inventorySlots[i];
            emptySlots[i] = emptySlot;
        }
        
        ItemImage.sprite = ItemToBuy.itemSprite;
        ItemName.text = ItemToBuy.name;
        ItemStatsText.text = StatText;
        ItemCostText.text = ItemToBuy.Cost + " Gold";
    }

    public virtual void BuyItemFunction()
    {   
        GoldDisplayCode goldDisplayRef = FindAnyObjectByType<GoldDisplayCode>();
        if(Inventory.gold >= ItemToBuy.Cost)
        {
            Inventory.gold -= ItemToBuy.Cost;
            for (int i = 0; i < emptySlots.Length; i++)
            {
                if (emptySlots[i].slottedItem == null)
                {
                    Instantiate(itemPrefab, emptySlots[i].transform).Initialize(ItemToBuy, emptySlots[i]);
                    break;
                }
            }
        }
        goldDisplayRef.UpdateGoldAmount();
    }
}
