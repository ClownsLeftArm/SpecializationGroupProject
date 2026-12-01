using NUnit.Framework;
using NUnit.Framework.Internal;
using System.Collections.Generic;
using System.Linq;
using TMPro;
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

    //inventory stuff
    [SerializeField] InventorySlot[] inventorySlots;
    [SerializeField] InventoryItem itemPrefab;
    [SerializeField] Inventory TheInventory;

    private string StatText;

    private void Start()
    {
        StatText = "Physical: " + ItemToBuy.Physical + "\n" + "Magical: " + ItemToBuy.Magic + "\n" + "Defence: " + ItemToBuy.Defence;
       

        ItemImage.sprite = ItemToBuy.itemSprite;
        ItemName.text = ItemToBuy.name;
        ItemStatsText.text = StatText;
        ItemCostText.text = ItemToBuy.Cost + "Gold";
    }

    public void BuyItemFunction()
    {   if(TheInventory.Gold >= ItemToBuy.Cost)
        {
            TheInventory.Gold -= ItemToBuy.Cost;
            for (int i = 0; i < inventorySlots.Length; i++)
            {
                if (inventorySlots[i].slottedItem == null)
                {
                    Instantiate(itemPrefab, inventorySlots[i].transform).Initialize(ItemToBuy, inventorySlots[i]);
                    break;
                }
            }
        }
    }

}
