using LitMotion;
using LitMotion.Extensions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Code.UI.Components
{
    public class HoverUI : MonoBehaviour,IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private RectTransform rectTransform;
        
        public virtual void OnPointerEnter(PointerEventData eventData)
        {
            //rectTransform.localScale = new Vector3(1.2f, 1.2f, 1f);
            LMotion.Create(rectTransform.localScale, new Vector3(1.2f, 1.2f, 1f), 0.3f)
                .WithEase(Ease.OutBack)
                .BindToLocalScale(rectTransform);
        }

        public virtual void OnPointerExit(PointerEventData eventData)
        {
            //rectTransform.localScale = new Vector3(1.0f, 1.0f, 1f);
            LMotion.Create(rectTransform.localScale, Vector3.one, 0.3f)
                .WithEase(Ease.OutBack)
                .BindToLocalScale(rectTransform);
        }
    }
}