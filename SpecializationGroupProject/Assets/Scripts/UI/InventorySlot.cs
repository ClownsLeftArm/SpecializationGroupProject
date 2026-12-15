using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
    public class InventorySlot : MonoBehaviour, IPointerClickHandler
    {
        public InventoryItem slottedItem;
        public SlotTag slotTag;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                if (Inventory.heldItem == null)
                {
                    Inventory.Singleton.SetHeldItem(slottedItem);
                }
                else
                { 
                    if (slotTag != SlotTag.None && Inventory.heldItem.myItem.slotTag != slotTag) return;
                    SwapItem(Inventory.heldItem);
                }
            
            }
        }

        public InventoryItem SetItem(InventoryItem item)
        {
            //Empty old slot
            InventoryItem oldItem = slottedItem;
            if (slotTag != SlotTag.None)
            {
                Inventory.Singleton.UpdateStats(item, oldItem);
            }
            slottedItem = item;
            if (slottedItem != null)
            {
                slottedItem.currentSlot = this;
                slottedItem.transform.SetParent(transform);
                slottedItem.transform.localPosition = Vector3.zero;
            }
            
            return oldItem;
        }
    
        public void SwapItem(InventoryItem newItem)
        {
            InventorySlot fromSlot = newItem.currentSlot;
            if (fromSlot == this)
            {
                Inventory.heldItem = null;
                SetItem(newItem);
                return;
            }
            Inventory.heldItem = SetItem(newItem);
            fromSlot.SetItem(Inventory.heldItem);
        }
        
        public void LowerStats(Player PlayerObjectRef)
        {
            if (slottedItem == null) return;
            {
                PlayerObjectRef.physicalResistance -= slottedItem.myItem.Defence;
                PlayerObjectRef.maxPhysicalDamage -= slottedItem.myItem.Physical;
                PlayerObjectRef.maxMagicalDamage-= slottedItem.myItem.Magic;
            }
        }
    }
}