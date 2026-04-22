using Code.Core.Events;
using Code.CoreSystem;
using Code.CoreSystem;
using JES.Code.SoundSystem;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Work.JES.Code.Event;

public class TitleBtn : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Button button;
    [SerializeField] private Image buttonImage;
    [SerializeField] private Sprite defaultSprite, hoverSprite;
    [SerializeField] private string sceneName;

    private void Awake()
    {
        button.onClick.AddListener(() =>
        {
            Bus<PlayUISoundEvent>.Raise(new PlayUISoundEvent(UISoundType.Basic));
            if (string.IsNullOrEmpty(sceneName))
            {
                Application.Quit();
                return;
            }
            Bus<FadeInOutEvent>.Raise(new FadeInOutEvent(false, () => UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName)));
        });
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        buttonImage.sprite = hoverSprite;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        buttonImage.sprite = defaultSprite;
    }
}
