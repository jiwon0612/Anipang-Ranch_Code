using System;
using Code.CoreSystem;
using Code.UI.Components;
using Work.JES.Code.Items;

namespace Code.Core.Events
{
    public static class UIEvents
    {
        public static readonly ClickInventorySlotEvent ClickInventorySlotEvent = new ClickInventorySlotEvent();
        public static readonly ClickItemTypeBtnEvent ClickItemTypeBtnEvent = new ClickItemTypeBtnEvent();
        public static readonly ClickPageBtnEvent  ClickPageBtnEvent = new ClickPageBtnEvent();
    }

    public class ClickInventorySlotEvent : IEvent
    {
        public ItemDataSO item;
        public ItemSlotUI slot;

        public ClickInventorySlotEvent Init(ItemDataSO item, ItemSlotUI slot)
        {
            this.item = item;
            this.slot = slot;
            return this;
        }
    }

    public class ClickItemTypeBtnEvent : IEvent
    {
        public ItemType type;

        public ClickItemTypeBtnEvent Init(ItemType type)
        {
            this.type = type;
            return this;
        }
    }

    public class ClickPageBtnEvent : IEvent
    {
        public int direction;

        public ClickPageBtnEvent Init(int direction)
        {
            this.direction = direction;
            return this;
        }
    }

    public struct FadeInOutEvent : IEvent
    {
        public bool IsIn;
        public Action OnComplete;

        public FadeInOutEvent(bool isIn, Action onComplete = null)
        {
            IsIn = isIn;
            OnComplete = onComplete;
        }
    }
}