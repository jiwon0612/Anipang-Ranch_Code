using Code.Core.Events;
using Code.CoreSystem;
using Code.Entities;
using Code.FSM;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using Work.JES.Code.Event;
using Work.JES.Code.Items;
using Work.JES.Code.Notes;
using Work.JES.Code.TutorialSystem;

namespace Code.Animals
{
    public class Animal : FSMEntity, IPoolable
    {
        [field:SerializeField] public AnipangDataSO Data { get; private set; }

        [field: SerializeField] public Transform ChaseTarget { get; private set; }
        [field: SerializeField] public bool IsCatch { get; set; } = true;
        [field: SerializeField] public bool IsInFence { get; private set; }
        public OrientedBounds CurrentFenceBounds { get; private set; }

        private float _dropTimer;
        
        [field: SerializeField] public PoolItemSO PoolItem { get; private set; }
        public GameObject GameObject => gameObject;
        
        private Pool _myPool;
        public bool IsEnable { get; set; }

        protected override void Awake()
        {
            IsEnable = false;
            base.Awake();
        }

        protected override void Update()
        {
            if (IsEnable)
                base.Update();
            
            if (IsInFence)
            {
                _dropTimer += Time.deltaTime;
                if (_dropTimer >= Data.dropDelay)
                {
                    _dropTimer = 0;
                    Bus<ItemDropEvent>.Raise(
                        DropItemEvents.ItemDropEvent.Init(Data.dropItemData.PoolItemSO, Data.dropItemData,transform.position, Quaternion.identity));
                }
            }
        }
        
        public void PushFence(OrientedBounds fenceBounds)
        {
            IsInFence = true;
            CurrentFenceBounds = fenceBounds;
            ChangeState("ENTERFENCE");
        }

        public void PopFence(Transform parent)
        {
            CurrentFenceBounds = new OrientedBounds();
            IsInFence = false;
            ChaseToTarget(parent);
            ChangeState("EXITFENCE");
        }

        public void ChaseToTarget(Transform target)
        {
            ChaseTarget = target;
            if (target != null)
                ChangeState("CHASE");
        }
        
        public void SetUpPool(Pool pool)
        {
            _myPool = pool;
        }

        public void ResetItem()
        {
            
        }
    }
}