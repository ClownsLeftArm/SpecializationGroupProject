using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
    public class InventorySlot : MonoBehaviour, IPointerClickHandler
    {
        public InventoryItem slottedItem;
        public SlotTag slotTag;
    
        private bool IsOccupied { get => slottedItem != null; }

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
            slottedItem = item;
            if (slottedItem != null)
            {
                slottedItem.currentSlot = this;
                slottedItem.transform.SetParent(transform);
                slottedItem.transform.localPosition = Vector3.zero;
            }

            if (slotTag != SlotTag.None)
            {
                Inventory.Singleton.SetEquippedItem(slotTag, slottedItem);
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
            SetItem(newItem);
            fromSlot.SetItem(Inventory.heldItem);
            
            // oldItem = Inventory.heldItem;
            // Inventory.heldItem = slottedItem;
            // slottedItem = oldItem;
            // slottedItem.transform.SetParent(transform);
            // slottedItem.transform.localPosition = Vector3.zero;
            // Inventory.heldItem.currentSlot = fromSlot;
            // slottedItem.currentSlot = null;
            // oldItem = null;
        }

    }
}