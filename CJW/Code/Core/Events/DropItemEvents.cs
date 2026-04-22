using Code.CoreSystem;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using Work.JES.Code.Items;

namespace Code.Core.Events
{
    public static class DropItemEvents
    {
        public static readonly ItemDropEvent ItemDropEvent = new ItemDropEvent();
    }

    public class ItemDropEvent : IEvent
    {
        public PoolItemSO poolItem;
        public ItemDataSO dropItem;
        public Vector3 position;
        public Quaternion rotation;

        public ItemDropEvent Init(PoolItemSO dropPoolItem, ItemDataSO dropItem, Vector3 position, Quaternion rotation)
        {
            this.poolItem = dropPoolItem;
            this.dropItem = dropItem;
            this.position = position;
            this.rotation = rotation;
            
            return this;
        }
    }
}