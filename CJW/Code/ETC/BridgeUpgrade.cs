using System;
using System.Collections.Generic;
using Code.Core.Interacts;
using Code.CoreSystem;
using UnityEngine;
using UnityEngine.Events;
using Code.Inventories;
using Code.UI.Containers;
using JES.Code.SoundSystem;
using Work.JES.Code.Event;
using Work.JES.Code.Items;

namespace Code.ETC
{
    //[Serializable]
    // public struct ResourceCost
    // {
    //     public ItemDataSO Resource;
    //     public int Cost;
    // }
    
    [Serializable]
    public struct BridgeUpgradeSet
    {
        public GameObject Dummy;
        public List<InventoryItemData> Cost;
    }
    
    public class BridgeUpgrade : MonoBehaviour, IInteractable
    {
        public UnityEvent UpgradeEvent;

        [SerializeField] private GameObject defaultObject;
        [SerializeField] private InventoryManagerSO inventory;
        [SerializeField] private List<BridgeUpgradeSet> upgradeSet;
        
        [SerializeField] private BridgeUpgradeUI infoObject;

        private int _currentUpgradeIndex = 0;
        public int CurrentUpgradeIndex => _currentUpgradeIndex;
        public List<BridgeUpgradeSet> UpgradeSet => upgradeSet;

        public void Interact()
        {
            if (_currentUpgradeIndex > upgradeSet.Count - 1) return;

            var cost =  upgradeSet[_currentUpgradeIndex].Cost;
            bool isCanUpgrade = true;
            for (int i = 0; i < cost.Count; i++)
            {
                if (inventory.GetItemCount(cost[i].itemData.Type, cost[i].itemData) < cost[i].itemCount)
                {
                    isCanUpgrade = false;
                    break;
                }
            }

            if (isCanUpgrade)
            {
                for (int i = 0; i < cost.Count; i++)
                {
                    if (!inventory.RemoveItem(cost[i].itemData, cost[i].itemCount))
                    {
                        Debug.Log($"{cost[i].itemData.Name} 이거 이상해");
                    }
                }
                
                upgradeSet[_currentUpgradeIndex].Dummy.SetActive(true);
                _currentUpgradeIndex++;
                //upgradeSet[_currentUpgradeIndex].Dummy.SetActive(true);
                UpgradeEvent?.Invoke();
                infoObject.Disable();
                Debug.Log("성공");
                Bus<PlayUISoundEvent>.Raise(new PlayUISoundEvent(UISoundType.Success));
                if (_currentUpgradeIndex > upgradeSet.Count - 1) return;
                infoObject.EnableFor(upgradeSet[_currentUpgradeIndex].Cost);
            }
            else
            {
                Bus<PlayUISoundEvent>.Raise(new PlayUISoundEvent(UISoundType.Fail));
                Debug.Log("실패");
            }
        }

        
    }
}