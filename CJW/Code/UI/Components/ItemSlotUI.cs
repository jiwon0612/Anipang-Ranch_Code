using System;
using Code.Core.Events;
using Code.CoreSystem;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Code.Inventories;
using JES.Code.SoundSystem;
using Work.JES.Code.Event;
using Work.JES.Code.Items;

namespace Code.UI.Components
{
    public class ItemSlotUI : HoverUI, IUIElement<InventoryItemData>, IPointerClickHandler
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private Image selectedImage;
        [SerializeField] private TextMeshProUGUI itemCountText;
        [SerializeField] private float clickAnimationTime = 0.2f;
        [SerializeField] private float clickAnimationValue = 0.75f;

        private Tween _clickTween;
        private InventoryItemData _inventoryItemData;
        
        private bool _isEnabled;

        private void Awake()
        {
            Bus<ClickInventorySlotEvent>.OnEvent += HandleSlotClickEvent;
        }

        private void OnDestroy()
        {
            Bus<ClickInventorySlotEvent>.OnEvent -= HandleSlotClickEvent;
        }

        private void HandleSlotClickEvent(ClickInventorySlotEvent evt)
        {
            if (evt.item == null) return;
            
            Selected(evt.slot == this);
        }

        public void EnableFor(InventoryItemData item)
        {
            _isEnabled = true;
            _inventoryItemData = item;


            if (item != null)
            {
                iconImage.color = new Color(1, 1, 1, 1);
                iconImage.sprite = _inventoryItemData.itemData.Icon;
                if (item.itemCount > 1)
                {
                    itemCountText.gameObject.SetActive(true);
                    itemCountText.text = $"x{item.itemCount}";
                }
                else
                    itemCountText.gameObject.SetActive(false);
            }
            else 
                iconImage.color = new Color(1, 1, 1, 0);
        }

        public void Disable()
        {
            iconImage.color = new Color(1, 1, 1, 0);
            _inventoryItemData = null;
            _isEnabled = false;
            iconImage.sprite = null;
            itemCountText.gameObject.SetActive(false);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_isEnabled) return; 
            
            
            if (_clickTween.IsActive())
                _clickTween.Complete();
            
            Bus<PlayUISoundEvent>.Raise(new PlayUISoundEvent(UISoundType.Basic));
            Debug.Log($"{gameObject.name}: OnPointerClick");
            _clickTween = transform.DOScale(new Vector2(clickAnimationValue, clickAnimationValue), clickAnimationTime / 2).SetLoops(2,LoopType.Yoyo)
                .OnComplete(() =>
                {
                    Bus<ClickInventorySlotEvent>.Raise(UIEvents.ClickInventorySlotEvent.Init(_inventoryItemData.itemData,this));
                });
        }

        public void Selected(bool isSelected)
        {
            //Bus<ClickInventorySlotEvent>.Raise(UIEvents.ClickInventorySlotEvent.Init(null,this));
            selectedImage.gameObject.SetActive(isSelected);
        }
    }
}