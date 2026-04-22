using System;
using Code.Core.Events;
using Code.CoreSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Code.ETC
{
    public class EndingTrigger : MonoBehaviour
    {
        [SerializeField] private LayerMask whatIsPlayer;
        [SerializeField] private string endingScene;
        
        private void OnTriggerEnter(Collider other)
        {
            if ((whatIsPlayer.value & (1 << other.gameObject.layer)) != 0)
            {
                Bus<FadeInOutEvent>.Raise(new FadeInOutEvent(false, () => SceneManager.LoadScene(endingScene)));
            }
        }
    }
}