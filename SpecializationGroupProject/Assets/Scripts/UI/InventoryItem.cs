using UI;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryItem : MonoBehaviour
{
    private Image itemIcon;
    public CanvasGroup canvasGroup;  // We'll see if we can work without this one or not

    public Item myItem;
    public InventorySlot currentSlot;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        itemIcon = GetComponent<Image>();
    }

    public void Initialize(Item item, InventorySlot slot)
    {
        currentSlot = slot;
        currentSlot.slottedItem = this;
        myItem = item;
        itemIcon.sprite = item.itemSprite;
    }
}
