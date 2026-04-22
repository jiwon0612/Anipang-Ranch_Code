using System.Collections.Generic;
using Code.UI.Components;
using UnityEngine;
using Code.Inventories;
using Work.JES.Code.Items;

namespace Code.UI.Containers
{
    public class InventoryPageUI : MonoBehaviour, IUIElement<List<InventoryItemData>, ItemType, int>
    {
        [SerializeField] private List<ItemSlotUI> slots;
        public List<ItemSlotUI> Slots => slots;
        public RectTransform RectTransform => transform as RectTransform;
        
        public ItemType CurrentItemType => _currentItemType;
        private ItemType  _currentItemType;


        public void EnableFor(List<InventoryItemData> itemList,  ItemType itemType, int page)
        {
            _currentItemType = itemType;
            for (int i = 0; i < slots.Count; i++)
            {
                if (i + ((page - 1) * slots.Count) <= itemList.Count - 1)
                    slots[i].EnableFor(itemList[i]);
                else
                    slots[i].EnableFor(null);
            }
        }

        public void Disable()
        {
            for (int i = 0; i < slots.Count; i++)
            {
                slots[i].Selected(false);
                slots[i].Disable();
            }
        }
    }
}