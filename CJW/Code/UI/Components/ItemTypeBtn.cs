using System;
using Code.Core.Events;
using Code.CoreSystem;
using DG.Tweening;
using JES.Code.SoundSystem;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Work.JES.Code.Event;
using Work.JES.Code.Items;

namespace Code.UI.Components
{
    public class ItemTypeBtn : HoverUI, IUIElement, IPointerClickHandler
    {
        [field: SerializeField] public ItemType ItemType { get; private set; }
        [SerializeField] private Image selectedImage;
        [SerializeField] private float clickAnimationTime = 0.2f;
        [SerializeField] private float clickAnimationValue = 0.75f;

        private Tween _clickTween;
        private bool _isEnabled;

        private void Awake()
        {
            Bus<ClickItemTypeBtnEvent>.OnEvent += HandleClickEvent;
        }

        private void OnDestroy()
        {
            Bus<ClickItemTypeBtnEvent>.OnEvent -= HandleClickEvent;
        }

        private void HandleClickEvent(ClickItemTypeBtnEvent evt)
        {
            Selected(evt.type == ItemType);
        }

        public void EnableFor()
        { 
            _isEnabled = true;
        }

        public void Disable()
        {
            _isEnabled = false;
            Selected(false);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_isEnabled) return;
            
            if (_clickTween.IsActive())
                _clickTween.Complete();

            selectedImage.gameObject.SetActive(true);
            Bus<PlayUISoundEvent>.Raise(new PlayUISoundEvent(UISoundType.Basic));
            _clickTween = transform
                .DOScale(new Vector2(clickAnimationValue, clickAnimationValue), clickAnimationTime / 2)
                .SetLoops(2, LoopType.Yoyo)
                .OnComplete(() => { Bus<ClickItemTypeBtnEvent>.Raise(UIEvents.ClickItemTypeBtnEvent.Init(ItemType)); });
        }

        public void Selected(bool isSelected)
        {
            selectedImage.gameObject.SetActive(isSelected);
        }
    }
}