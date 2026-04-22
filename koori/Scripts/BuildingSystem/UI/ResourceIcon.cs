using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResourceIcon : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text amountText;

    public void SetIcon(Sprite sprite)
    {
        icon.sprite = sprite;
    }
    public void SetAmount(int amount)
    {
        amountText.text = amount.ToString();
    }
}
