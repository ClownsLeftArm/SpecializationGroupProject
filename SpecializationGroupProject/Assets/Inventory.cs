using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
public static Inventory Singleton;
public static InventoryItem carriedItem;

[SerializeField] InventorySlot[] inventorySlots;

[SerializeField] Transform draggablesTransform;
[SerializeField] InventoryItem itemPrefab;

[Header("Item List")]
[SerializeField] public Item[] items;

[Header("Testing")]
[SerializeField] Button giveItemButton;

    void Awake()
    {
        Singleton = this;
        giveItemButton.onClick.AddListener(delegate { SpawnInventoryItem(); } );
    }

    public void SpawnInventoryItem()
    {
        Item randomItem;
        Debug.Log("Item Given!");
        // if (randomItem == null)
        // {
            int random = Random.Range(0, items.Length);
            randomItem = items[random];
       // }
        for (int i = 0; i<inventorySlots.Length; i++)
        {
            if (inventorySlots[i].currentItem == null)
            {
                Instantiate(itemPrefab, inventorySlots[i].transform).Initialize(randomItem, inventorySlots[i]);
                break;
            }
        }
    }

    void Update()
    {
        if (carriedItem == null) return;
        
        carriedItem.transform.position = Input.mousePosition;
    }

    public void SetCarriedItem(InventoryItem item)
    {
        if (carriedItem != null)
        {
            if (item.currentSlot.slotTag != SlotTag.None && item.currentSlot.slotTag != carriedItem.myItem.slotTag) return;
            item.currentSlot.SetItem(carriedItem);
        }

        if (item.currentSlot.slotTag != SlotTag.None)
        {
            SetEquippedItem(item.currentSlot.slotTag, null);
        }
        
        carriedItem = item;
        carriedItem.canvasGroup.blocksRaycasts = false;
        item.transform.SetParent(draggablesTransform);
    }

    public void SetEquippedItem(SlotTag slotTag, InventoryItem item = null)
    {
        switch (slotTag)
        {
            case SlotTag.Head:
                if (item == null)
                {
                    
                }
                else
                {
                    
                }
                break;
            case SlotTag.Chest:
                break;
            case SlotTag.Legs:
                break;
            case SlotTag.Feet:
                break;
        }
    }
}
