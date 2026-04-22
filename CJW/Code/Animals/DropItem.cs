using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using UnityEngine.AI;
using Work.JES.Code.Items;

namespace Code.Animals
{
    public class DropItem : MonoBehaviour, IPoolable
    {
        [field:SerializeField] public PoolItemSO PoolItem { get; private set; }
        public GameObject GameObject => gameObject;

        private Pool _myPool;
        public ItemDataSO DropItemData { get; private set; }

        public void Init(ItemDataSO item, Vector3 position, Quaternion rotation)
        {
            DropItemData = item;
            transform.rotation = rotation;
            if (NavMesh.SamplePosition(position, out NavMeshHit hit, 1f, NavMesh.AllAreas))
                transform.position = hit.position;
        }
        
        public void SetUpPool(Pool pool)
        {
            _myPool = pool;
        }

        public void ResetItem()
        {
            DropItemData = null;
        }

        public void Collected()
        {
            _myPool.Push(this);
        }
    }
}