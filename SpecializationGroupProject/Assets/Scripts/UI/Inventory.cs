using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
public static Inventory Singleton;
public static InventoryItem heldItem;
public static int gold = 500;
[SerializeField] private int startGold;

[SerializeField] private TextMeshProUGUI PhysicalStatText;
[SerializeField] private TextMeshProUGUI MagicalStatText;
[SerializeField] private TextMeshProUGUI DefenceStatText;

private Player PlayerObjectRef;

[SerializeField] public InventorySlot[] inventorySlots;
[SerializeField] public InventorySlot[] equipmentSlots;

[SerializeField] Transform draggablesTransform;
[SerializeField] InventoryItem itemPrefab;
public GameObject visualHeldItem;

[Header("Item List")]
[SerializeField] public Item[] items;

// [Header("Testing")]
// [SerializeField] Button giveItemButton;

    private void Awake()
    {
        Singleton = this;
        //giveItemButton.onClick.AddListener(delegate { SpawnInventoryItem(); } );
        PlayerObjectRef = FindAnyObjectByType<Player>();
        UpdateStats(null, null);
    }

    private void OnEnable()
    {
        GoldDisplayCode goldDisplayRef = FindAnyObjectByType<GoldDisplayCode>();
        goldDisplayRef.UpdateGoldAmount();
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
        heldItem = item;
        heldItem.canvasGroup.blocksRaycasts = false;
        item.transform.SetParent(draggablesTransform);
    }

    public void UpdateStats(InventoryItem newItem, InventoryItem Olditem = null)
    {
        //Foreach Stat in PlayerObject, add on modifier and then rewrite numbers
        if (Olditem != null)
        {
            Debug.Log(Olditem);
        LowerStats(Olditem);
        }
        if (newItem != null)
        {
            Debug.Log(newItem);
            AddStats(newItem);
        }
        PhysicalStatText.SetText("Physical: " + PlayerObjectRef.maxPhysicalDamage);
        MagicalStatText.SetText("Magical: " + PlayerObjectRef.maxMagicalDamage);
        DefenceStatText.SetText("Defence: " + PlayerObjectRef.physicalResistance);
    }

    public void AddStats(InventoryItem item)
    {
            PlayerObjectRef.physicalResistance += item.myItem.Defence;
            PlayerObjectRef.maxPhysicalDamage += item.myItem.Physical;
            PlayerObjectRef.maxMagicalDamage += item.myItem.Magic;
            Debug.Log("Increased physical stat by: " + item.myItem.Physical);
    }

    public void LowerStats(InventoryItem item)
    {
        //Debug.Log(equipmentSlots[i].slottedItem.name);
        Debug.Log("Lowered Physical stat by: " + item.myItem.Physical);
        PlayerObjectRef.physicalResistance -= item.myItem.Defence;
        PlayerObjectRef.maxMagicalDamage -= item.myItem.Magic;
        PlayerObjectRef.maxPhysicalDamage -= item.myItem.Physical;
    }
}
