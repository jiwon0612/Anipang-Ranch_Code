using Code.Core.Events;
using Code.CoreSystem;
using DG.Tweening;
using JES.Code.SoundSystem;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using Work.JES.Code.Event;

namespace Code.UI.Components
{
    public enum PageBtnType
    {
        Before = -1,
        Next = 1
    }
    
    public class PageBtn : HoverUI, IUIElement, IPointerClickHandler
    {
        [SerializeField] private PageBtnType type;
        
        [SerializeField] private float clickAnimationTime = 0.2f;
        [SerializeField] private float clickAnimationValue = 0.75f;

        private Tween _clickTween;
        
        public void EnableFor()
        {
            
        }

        public void Disable()
        {
            
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_clickTween.IsActive())
                _clickTween.Complete();
            
            Bus<PlayUISoundEvent>.Raise(new PlayUISoundEvent(UISoundType.Basic));
            _clickTween = transform
                .DOScale(new Vector2(clickAnimationValue, clickAnimationValue), clickAnimationTime / 2)
                .SetLoops(2, LoopType.Yoyo).
                OnComplete(() => Bus<ClickPageBtnEvent>.Raise(UIEvents.ClickPageBtnEvent.Init((int)type)));
        }
    }
}