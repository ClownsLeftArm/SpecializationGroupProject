using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IPointerClickHandler
{
    public InventoryItem currentItem {get; set;}
    public SlotTag slotTag;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (Inventory.carriedItem == null) return;
            if (slotTag != SlotTag.None && Inventory.carriedItem.myItem.slotTag != slotTag) return;
            SetItem(Inventory.carriedItem);
        }
    }

    public void SetItem(InventoryItem item)
    {
        Inventory.carriedItem = null;
        //Empty old slot
        item.currentSlot.currentItem = null;
        
        currentItem = item;
        currentItem.currentSlot = this;
        currentItem.transform.SetParent(transform);
        currentItem.canvasGroup.blocksRaycasts = true;

        if (slotTag != SlotTag.None)
        {
            Inventory.Singleton.SetEquippedItem(slotTag, currentItem);
        }
    }

}