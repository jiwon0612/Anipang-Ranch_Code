using UnityEngine;

namespace Code.FSM
{
    [CreateAssetMenu(fileName = "StateSO", menuName = "SO/FSM/State", order = 0)]
    public class StateSO : ScriptableObject
    {
        public string stateName;
        public string className;

        public int animationHash;

        private void OnValidate()
        {
            animationHash = Animator.StringToHash(stateName);
        }
    }
}