using System;
using System.Collections;
using Code.Core.Events;
using Code.CoreSystem;
using Code.UI.Components;
using Core.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Work.JES.Code.Items;

namespace Code.UI.Containers
{
    public class InventoryInfoContainerUI : MonoBehaviour, IUIElement<ItemDataSO>
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI descriptionText;
        [SerializeField] private float textAnimationTime = 0.2f;

        private ItemSlotUI _currentDisplaySlot;
        
        private Coroutine _nameTextCoroutine;
        private Coroutine _descriptionTextCoroutine;
        
        private void Awake()
        {
            Bus<ClickInventorySlotEvent>.OnEvent += HandleClickEvent;
            Disable();
        }

        private void OnDestroy()
        {
            Bus<ClickInventorySlotEvent>.OnEvent -= HandleClickEvent;
        }

        private void HandleClickEvent(ClickInventorySlotEvent evt)
        {
            if (evt.item == null)
            {
                Disable();
                return;
            }
            
            if (_currentDisplaySlot == evt.slot) return;
            
            _currentDisplaySlot = evt.slot;
            EnableFor(evt.item);
        }

        public void EnableFor(ItemDataSO item)
        {
            iconImage.color = new Color(1, 1, 1, 1);
            iconImage.sprite = item.Icon;
            
            if (_nameTextCoroutine != null)
                StopCoroutine(_nameTextCoroutine);
            if (_descriptionTextCoroutine != null)
                StopCoroutine(_descriptionTextCoroutine);
            
            _nameTextCoroutine = StartCoroutine(nameText.TextAnimation(item.Name,textAnimationTime));
            _descriptionTextCoroutine = StartCoroutine(descriptionText.TextAnimation(item.Description,textAnimationTime));
        }

        // private IEnumerator TextAnimation(TextMeshProUGUI textUI, string text, Action endCallback = null)
        // {
        //     textUI.SetText(text);
        //     textUI.maxVisibleCharacters = 0;
        //
        //     for (int i = 0; i < text.Length; i++)
        //     {
        //         textUI.maxVisibleCharacters++;
        //         yield return _textAnimationWait;
        //     }
        //     
        //     endCallback?.Invoke();
        // }

        public void Disable()
        {
            _currentDisplaySlot = null;
            iconImage.sprite = null;
            iconImage.color = new Color(1, 1, 1, 0);
            
            nameText.SetText("");
            descriptionText.SetText("");
        }
    }
}