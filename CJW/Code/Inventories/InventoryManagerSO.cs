using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Work.JES.Code.Items;

namespace Code.Inventories
{
    [Serializable]
    public struct InventorySet
    {
        public ItemType itemType;
        public List<InventoryItemData> itemList;
    }

    [Serializable]
    public class InventoryItemData
    {
        public ItemDataSO itemData;
        public int itemCount = 0;
    }

    [CreateAssetMenu(fileName = "InventoryManagerSO", menuName = "SO/Manager/Inventory", order = 0)]
    public class InventoryManagerSO : ScriptableObject
    {
        public List<InventorySet> inventory;

        public bool AddItem(ItemDataSO data, int count = 1)
        {
            List<InventoryItemData> itemList = inventory.Find((inven) => inven.itemType == data.Type).itemList;
            if (itemList == null)
            {
                Debug.Log("실패");
                return false;
            }

            //itemList.Add(data);
            InventoryItemData inventoryItemData = itemList.Find(itemData => itemData.itemData == data);
            if (inventoryItemData == null)
            {
                inventoryItemData = new InventoryItemData();
                inventoryItemData.itemData = data;
                inventoryItemData.itemCount += count;
                itemList.Add(inventoryItemData);
            }
            else
                inventoryItemData.itemCount += count;

            return true;
        }

        public bool RemoveItem(ItemDataSO data, int count = 1)
        {
            List<InventoryItemData> itemList = inventory.Find((inven) => inven.itemType == data.Type).itemList;
            if (itemList == null)
                return false;

            //return itemList.Remove(data);
            InventoryItemData inventoryItemData = itemList.Find(itemData => itemData.itemData == data);
            if (inventoryItemData == null)
                return false;

            if (inventoryItemData.itemCount < count)
                return false;
            
            inventoryItemData.itemCount -= count;
            if (inventoryItemData.itemCount == 0)
                itemList.Remove(inventoryItemData);
            return true;
        }

        public List<InventoryItemData> GetItemList(ItemType type)
        {
            List<InventoryItemData> itemList = inventory.Find((inven) => inven.itemType == type).itemList;
            return itemList;
        }

        public int GetItemListCount(ItemType type)
        {
            List<InventoryItemData> itemList = inventory.Find((inven) => inven.itemType == type).itemList;
            int cnt = 0;
            for (int i = 0; i < itemList.Count; i++)
            {
                cnt += itemList[i].itemCount;
            }

            return cnt;
        }

        public int GetItemCount(ItemType type, ItemDataSO data)
        {
            List<InventoryItemData> itemList = inventory.Find((inven) => inven.itemType == type).itemList;
            if (itemList == null) return -1;
            //itemList.Count(x => x.Name == itemData.name);
            
            InventoryItemData itemData = itemList.Find(item => item.itemData == data);
            if (itemData == null) return 0;
            return itemData.itemCount;
        }

        public void Clear()
        {
            for (int i = 0; i < inventory.Count; i++)
            {
                inventory[i].itemList.Clear();
            }
        }
    }
}