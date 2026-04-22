using Code.Inventories;
using UnityEngine;

namespace Code.Core.Managers
{
    public class InventoryManagerMono : MonoBehaviour
    {
        [SerializeField] private InventoryManagerSO inventoryManager;

        private void Awake()
        {
            inventoryManager.Clear();
        }
    }
}