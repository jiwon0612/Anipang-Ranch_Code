using System;
using Code.Core.Events;
using Code.CoreSystem;
using Code.Entities;
using UnityEngine;

namespace Code.Core.Managers
{
    public class PlayerManager : MonoBehaviour
    {
        [SerializeField] private Transform point;
        [SerializeField] private LayerMask whatIsPlayer;
        
        private void OnTriggerEnter(Collider other)
        {
            if ((whatIsPlayer.value & (1 << other.gameObject.layer)) != 0) 
            {
                if (other.TryGetComponent(out Player.Player player))
                {
                    player.GetCompo<EntityCharacterMovement>().IsEnable = false;
                    FadeInOutEvent evt = new FadeInOutEvent(false, () =>
                    {
                        other.transform.position = point.position;
                        player.GetCompo<EntityCharacterMovement>().IsEnable = true;
                        Bus<FadeInOutEvent>.Raise(new FadeInOutEvent(true));
                    });
                    Bus<FadeInOutEvent>.Raise(evt);
                }
                
            }
        }
    }
}