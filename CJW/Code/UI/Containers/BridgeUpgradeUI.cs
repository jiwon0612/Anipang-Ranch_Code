using System;
using System.Collections.Generic;
using Code.ETC;
using Code.Inventories;
using Code.UI.Components;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.Containers
{
    public class BridgeUpgradeUI : MonoBehaviour,  IUIElement<List<InventoryItemData>>
    {
        [SerializeField] private ItemSlotUI itemSlotPrefab;
        [SerializeField] private Image gridImage;

        private Stack<ItemSlotUI> itemSlotStack = new  Stack<ItemSlotUI>();

        private void Awake()
        {
            //Disable();
        }

        public void EnableFor(List<InventoryItemData> item)
        {
            itemSlotStack = new Stack<ItemSlotUI>();
            gridImage.gameObject.SetActive(true);
            for (int i = 0; i < item.Count; i++)
            {
                ItemSlotUI slot = Instantiate(itemSlotPrefab, gridImage.transform);
                slot.EnableFor(item[i]);
                itemSlotStack.Push(slot);
            }
        }

        private void Update()
        {
            Vector3 dir = transform.position - Camera.main.transform.position;
            transform.rotation = Quaternion.LookRotation(dir);
        }

        public void Disable()
        {
            while (itemSlotStack.Count > 0)
            {
                var slot = itemSlotStack.Pop();
                slot.Disable();
                Destroy(slot.gameObject);
            }
            
            gridImage.gameObject.SetActive(false);
        }
        
        
    }
}