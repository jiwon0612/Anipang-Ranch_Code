using Code.UI.Containers;
using UnityEngine;

namespace Code.ETC
{
    public class BridgeUpgradeUITrigger : MonoBehaviour
    {
        [SerializeField] private LayerMask whatIsPlayer;
        [SerializeField] private BridgeUpgrade bridgeUpgrade;
        
        [SerializeField] private BridgeUpgradeUI infoObject;
        
        
        private void Awake()
        {
            infoObject.Disable();
        }
        
        private void OnTriggerEnter(Collider other)
        {
            if ((whatIsPlayer.value & (1 << other.gameObject.layer)) != 0)
            {
                if (bridgeUpgrade.CurrentUpgradeIndex > bridgeUpgrade.UpgradeSet.Count - 1) return;
                infoObject.EnableFor(bridgeUpgrade.UpgradeSet[bridgeUpgrade.CurrentUpgradeIndex].Cost);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if ((whatIsPlayer.value & (1 << other.gameObject.layer)) != 0)
            {
                if (bridgeUpgrade.CurrentUpgradeIndex > bridgeUpgrade.UpgradeSet.Count - 1) return;
                infoObject.Disable();
            }
        }
    }
}