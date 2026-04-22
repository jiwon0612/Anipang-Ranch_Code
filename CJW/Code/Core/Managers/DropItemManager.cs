using System;
using Code.Animals;
using Code.Core.Events;
using Code.CoreSystem;
using GondrLib.Dependencies;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Core.Managers
{
    public class DropItemManager : MonoBehaviour
    {
        [Inject] private PoolManagerMono _poolManager;
        
        private void Awake()
        {
            Bus<ItemDropEvent>.OnEvent += HandleDropEvent;
        }

        private void OnDestroy()
        {
            Bus<ItemDropEvent>.OnEvent -= HandleDropEvent;
        }

        private void HandleDropEvent(ItemDropEvent evt)
        {
            DropItem item = _poolManager.Pop<DropItem>(evt.dropItem.PoolItemSO);
            item.Init(evt.dropItem,evt.position,evt.rotation);
            Debug.Log($"{item.PoolItem.poolingName} 드랍");
        }
    }
}