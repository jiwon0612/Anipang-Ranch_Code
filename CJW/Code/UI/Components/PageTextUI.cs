using TMPro;
using UnityEngine;

namespace Code.UI.Components
{
    public class PageTextUI : MonoBehaviour, IUIElement<int>
    {
        [SerializeField] private TextMeshProUGUI pageText;
        
        public void EnableFor(int item)
        {
            pageText.text = item.ToString();
        }

        public void Disable()
        {
            const string pageDefault = "1";
            pageText.text = pageDefault;
        }
    }
}