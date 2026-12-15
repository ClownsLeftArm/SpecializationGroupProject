using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
public static Inventory Singleton;
public static InventoryItem heldItem;
public static int gold = 500;

[SerializeField] private TextMeshProUGUI PhysicalStatText;
[SerializeField] private TextMeshProUGUI MagicalStatText;
[SerializeField] private TextMeshProUGUI DefenceStatText;

private PlayerObject PlayerObjectRef;

[SerializeField] public InventorySlot[] inventorySlots;
[SerializeField] public InventorySlot[] equipmentSlots;

[SerializeField] Transform draggablesTransform;
[SerializeField] InventoryItem itemPrefab;

[Header("Item List")]
[SerializeField] public Item[] items;

// [Header("Testing")]
// [SerializeField] Button giveItemButton;

    private void Awake()
    {
        Singleton = this;
        //giveItemButton.onClick.AddListener(delegate { SpawnInventoryItem(); } );
        PlayerObjectRef = FindAnyObjectByType<PlayerObject>();
        UpdateStats();
    }

    public void SpawnInventoryItem()
    {
        Item randomItem;
        Debug.Log("Item Given!");
        int random = Random.Range(0, items.Length);
        randomItem = items[random];
        for (int i = 0; i<inventorySlots.Length; i++)
        {
            if (inventorySlots[i].slottedItem == null)
            {
                Instantiate(itemPrefab, inventorySlots[i].transform).Initialize(randomItem, inventorySlots[i]);
                break;
            }
        }
    }

    void Update()
    {
        if (heldItem == null) return;
        
        heldItem.transform.position = Input.mousePosition;
    }

    public void SetHeldItem(InventoryItem item)
    {
        if (item == null) return;
        if (heldItem != null)
        {
            if (item.currentSlot.slotTag != SlotTag.None && item.currentSlot.slotTag != heldItem.myItem.slotTag) return;
            item.currentSlot.SetItem(heldItem);
            heldItem = null;
        }
        
        if (item.currentSlot.slotTag != SlotTag.None)
        {
        SetEquippedItem(item.currentSlot.slotTag, null);
        }
        
        heldItem = item;
        heldItem.canvasGroup.blocksRaycasts = false;
        item.transform.SetParent(draggablesTransform);
    }

    public void SetEquippedItem(SlotTag slotTag, InventoryItem item = null)
    {
        switch (slotTag)
        {
            case SlotTag.Head:
                if (item == null) return;
                UpdateStats(item);
                break;
            case SlotTag.Chest:
                if (item == null) return;
                UpdateStats(item);
                break;
            case SlotTag.Legs:
                if (item == null) return;
                UpdateStats(item);
                break;
            case SlotTag.Weapon:
                if (item == null) return;
                UpdateStats(item);
                break;
        }
    }

    public void UpdateStats(InventoryItem item = null)
    {
        //Foreach Stat in PlayerObject, add on modifier and then rewrite numbers
        AddStats(item);
        
        PhysicalStatText.SetText("Physical: " + PlayerObjectRef.PhysicalDmg);
        MagicalStatText.SetText("Magical: " + PlayerObjectRef.MagicalDmg);
        DefenceStatText.SetText("Defence: " + PlayerObjectRef.Defence);
    }

    public void AddStats(InventoryItem item = null)
    {
        if (item != null)
        {
            PlayerObjectRef.Defence += item.myItem.Defence;
            PlayerObjectRef.PhysicalDmg += item.myItem.Physical;
            PlayerObjectRef.MagicalDmg += item.myItem.Magic;
        }
    }
}
