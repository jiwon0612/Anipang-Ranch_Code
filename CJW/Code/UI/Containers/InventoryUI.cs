using UnityEngine;
using Work.JES.Code.UI;

namespace Code.UI.Containers
{
    public class InventoryUI : MonoBehaviour
    {
        [SerializeField] private  InventoryPageSelectedUI inventoryPageSelectedUI;
        [SerializeField] private GameObject inventory;

        public void SetEnabled(bool isEnabled)
        {
            inventory.SetActive(isEnabled);
            if (isEnabled)
                inventoryPageSelectedUI.EnableFor();
            else 
                inventoryPageSelectedUI.Disable();
        }
    }
}