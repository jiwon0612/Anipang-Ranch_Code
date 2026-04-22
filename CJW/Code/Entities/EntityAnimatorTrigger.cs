using System;
using UnityEngine;

namespace Code.Entities
{
    public class EntityAnimatorTrigger : MonoBehaviour,IEntityCompo
    {
        public event Action OnAnimationEndTrigger;
        public event Action OnAnimationJumpTrigger;
        
        private Entity _entity;
        
        public void Initialize(Entity entity)
        {
            _entity = entity;
        }
        
        public void AnimationEnd() => OnAnimationEndTrigger?.Invoke();
        public void JumpTrigger() => OnAnimationJumpTrigger?.Invoke();
    }
}