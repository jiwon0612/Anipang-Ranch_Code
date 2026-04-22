using UnityEngine;

namespace Code.Entities
{
    public class EntityAnimator : MonoBehaviour, IEntityCompo
    {
        protected Animator _animator;
        protected Entity _entity;
        
        public virtual void Initialize(Entity entity)
        {
            _animator = GetComponent<Animator>();
        }

        public void ApplyRootMotion(bool isApplyMotion)
        {
            _animator.applyRootMotion = isApplyMotion;
        }
        
        public void SetParam(int paramHash,int value) => _animator.SetInteger(paramHash, value);
        public void SetParam(int paramHash, float value) => _animator.SetFloat(paramHash, value);
        public void SetParam(int paramHash, bool value) => _animator.SetBool(paramHash, value);
        public void SetParam(int paramHash) => _animator.SetTrigger(paramHash);
        public void SetParam(int hash, float value, float dampTime)
            => _animator.SetFloat(hash, value, dampTime, Time.deltaTime);
        public void GetParam(int paramHash, out float value) => value = _animator.GetFloat(paramHash);
    }
}