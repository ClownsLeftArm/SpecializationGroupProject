using NUnit.Framework;
using NUnit.Framework.Internal;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class StoreItem : MonoBehaviour
{
    //store stuff
    [SerializeField] Item ItemToBuy;
    [SerializeField] TextMeshProUGUI ItemName;
    [SerializeField] Image ItemImage;
    [SerializeField] TextMeshProUGUI ItemStatsText;
    [SerializeField] TextMeshProUGUI ItemCostText;

    private Inventory inventoryRef;
    //inventory stuff
    InventorySlot[] emptySlots = new InventorySlot[24];
    [SerializeField] InventoryItem itemPrefab;

    private string StatText;

    private void Start()
    {
        StatText = "Physical: " + ItemToBuy.Physical + "\n" + "Magical: " + ItemToBuy.Magic + "\n" + "Defence: " + ItemToBuy.Defence;
        inventoryRef = FindAnyObjectByType<Inventory>();
        
        for (int i = 0; i < emptySlots.Length; i++)
        {
            InventorySlot emptySlot = inventoryRef.inventorySlots[i];
            if (emptySlot.slotTag == SlotTag.None)
            {
                emptySlots[i] = emptySlot;
            }
        }
        ItemImage.sprite = ItemToBuy.itemSprite;
        ItemName.text = ItemToBuy.name;
        ItemStatsText.text = StatText;
        ItemCostText.text = ItemToBuy.Cost + "Gold";
    }

    public void BuyItemFunction()
    {   if(Inventory.Gold >= ItemToBuy.Cost)
        {
            Inventory.Gold -= ItemToBuy.Cost;
            for (int i = 0; i < emptySlots.Length; i++)
            {
                if (emptySlots[i].slottedItem == null)
                {
                    Instantiate(itemPrefab, emptySlots[i].transform).Initialize(ItemToBuy, emptySlots[i]);
                    break;
                }
            }
        }
    }

}
