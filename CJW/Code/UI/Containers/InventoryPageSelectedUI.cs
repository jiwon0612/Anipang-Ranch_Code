using System;
using System.Collections.Generic;
using Code.Core.Events;
using Code.CoreSystem;
using Code.UI.Components;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using Code.Inventories;
using Work.JES.Code.Items;

namespace Code.UI.Containers
{
    public class InventoryPageSelectedUI : MonoBehaviour, IUIElement
    {
        [SerializeField] private InventoryManagerSO inventoryManager;
        [SerializeField] private List<ItemTypeBtn> itemTypeBtnList;

        [SerializeField] private InventoryPageUI inventoryPageUI;
        [SerializeField] private InventoryPageUI inventoryGhostUI;
        [SerializeField] private PageTextUI pageTextUI;

        [SerializeField] private float ghostXPosition;

        [SerializeField] private float pageMoveAnimationTime;

        private ItemType _currentItemType;
        private int _currentPageCount;

        private Tween _pageMoveTween1;
        private Tween _pageMoveTween2;

        private void Awake()
        {
            Bus<ClickItemTypeBtnEvent>.OnEvent += HandleClickItemTypeBtnEvent;
            Bus<ClickPageBtnEvent>.OnEvent += HandlePageBtnEvent;
        }

        private void OnDestroy()
        {
            Bus<ClickItemTypeBtnEvent>.OnEvent -= HandleClickItemTypeBtnEvent;
            Bus<ClickPageBtnEvent>.OnEvent -= HandlePageBtnEvent;
        }

        private void HandlePageBtnEvent(ClickPageBtnEvent evt)
        {
            int nextPage = _currentPageCount + evt.direction;
            if (nextPage <= 0)
            {
                ItemType nextItemType = _currentItemType - 1;
                if (nextItemType <= ItemType.None) return;
                
                float nextItemListCount = inventoryManager.GetItemListCount(nextItemType);
                int nextItemListMaxPage = 1;
                if (!Mathf.Approximately(nextItemListCount, 0f))
                    nextItemListMaxPage = Mathf.CeilToInt(nextItemListCount / inventoryPageUI.Slots.Count);
                
                itemTypeBtnList[(int)_currentItemType - 1].Selected(false);
                itemTypeBtnList[(int)nextItemType - 1].Selected(true);
                PageSwap(nextItemType,nextItemListMaxPage);
                return;
            }
            
            float currentItemListCount = inventoryManager.GetItemListCount(_currentItemType);
            int maxPage = 1;
            if (!Mathf.Approximately(currentItemListCount, 0f))
                maxPage = Mathf.CeilToInt(currentItemListCount / inventoryPageUI.Slots.Count);
            
            if (nextPage > maxPage)
            {
                ItemType nextItemType = _currentItemType + 1;
                if (nextItemType >= ItemType.Max)
                    return;
                
                itemTypeBtnList[(int)_currentItemType - 1].Selected(false);
                itemTypeBtnList[(int)nextItemType - 1].Selected(true);
                PageSwap(nextItemType, 1);
                return;
            }
            
            PageSwap(_currentItemType, nextPage);
        }

        private void HandleClickItemTypeBtnEvent(ClickItemTypeBtnEvent evt)
        {
            if (_currentItemType == evt.type) return;

            PageSwap(evt.type,1);
        }

        public void EnableFor()
        {
            itemTypeBtnList[0].Selected(true);
            PageSwap(ItemType.DropItem, 1,true);
            for (int i = 0; i < itemTypeBtnList.Count; i++)
            {
                itemTypeBtnList[i].EnableFor();
            }
        }

        public void PageSwap(ItemType type, int page, bool animationSkip = false)
        {
            Bus<ClickInventorySlotEvent>.Raise(UIEvents.ClickInventorySlotEvent.Init(null,null));
            int value = 0;

            if (_currentPageCount != page)
                value = (int)Mathf.Sign(_currentPageCount - page);
            
            if (_currentItemType != type)
                value = (int)Mathf.Sign(inventoryPageUI.CurrentItemType - type);

            if (value == 0)
                value = 1;
            
            _currentPageCount = page;
            _currentItemType = type;
            pageTextUI.EnableFor(_currentPageCount);
            List<InventoryItemData> list = inventoryManager.GetItemList(type);
            Debug.Assert(list != null, $"{type}을 못찾음");
            inventoryGhostUI.EnableFor(list, type, page);
            inventoryGhostUI.RectTransform.anchoredPosition = 
                new Vector2(-value * ghostXPosition, inventoryGhostUI.RectTransform.anchoredPosition.y);

            if (animationSkip)
            {
                inventoryPageUI.Disable();
                inventoryGhostUI.RectTransform.anchoredPosition = new Vector2(0,  inventoryGhostUI.RectTransform.anchoredPosition.y);
                inventoryPageUI.RectTransform.anchoredPosition = 
                    new Vector2(value * ghostXPosition, inventoryPageUI.RectTransform.anchoredPosition.y);
            }
            else
            {
                if (_pageMoveTween1.IsActive() || _pageMoveTween1 != null)
                {
                    _pageMoveTween1.Kill();
                }

                if (_pageMoveTween2.IsActive() || _pageMoveTween2 != null)
                {
                    _pageMoveTween2.Kill();
                    inventoryPageUI.Disable();
                }

                InventoryPageUI ui = inventoryPageUI;
                

                _pageMoveTween1 = inventoryGhostUI.RectTransform.DOAnchorPosX(0, pageMoveAnimationTime);
                _pageMoveTween2 = inventoryPageUI.RectTransform
                    .DOAnchorPosX(value * ghostXPosition, pageMoveAnimationTime)
                    .OnComplete(() => ui.Disable());
            }
            (inventoryGhostUI, inventoryPageUI) = (inventoryPageUI, inventoryGhostUI);
        }

        public void Disable()
        {
            for (int i = 0; i < itemTypeBtnList.Count; i++)
            {
                itemTypeBtnList[i].Disable();
            }
            inventoryPageUI.Disable();
            inventoryGhostUI.Disable();
            pageTextUI.Disable();
        }
    }
}