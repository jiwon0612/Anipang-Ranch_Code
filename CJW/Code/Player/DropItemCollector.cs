using System;
using Code.Animals;
using Code.CoreSystem;
using Code.Entities;
using UnityEngine;
using Code.Inventories;
using UnityEngine.Events;
using Work.JES.Code.Event;
using Work.JES.Code.TutorialSystem;

namespace Code.Player
{
    public class DropItemCollector : MonoBehaviour, IEntityCompo
    {
        public UnityEvent OnGetDropItemEvent;
        
        [SerializeField] private InventoryManagerSO inventory;
        [SerializeField] private LayerMask whatIsDropItem;
        [SerializeField] private int dropCount;
        [SerializeField] private float collectedRadius = 2;
        
        private Collider[]  _result;
        
        public void Initialize(Entity entity)
        {
            _result = new Collider[dropCount];
        }

        private void Update()
        {
            int cnt = Physics.OverlapSphereNonAlloc(transform.position, collectedRadius, _result, whatIsDropItem.value);
            for (int i = 0; i < cnt; i++)
            {
                if (_result[i].TryGetComponent(out DropItem item))
                {
                    inventory.AddItem(item.DropItemData);
                    item.Collected();
                    Bus<TutorialActionEvent>.Raise(new TutorialActionEvent(TutorialType.GetDropItem));
                    OnGetDropItemEvent?.Invoke();
                }
            }
        }
    }
}