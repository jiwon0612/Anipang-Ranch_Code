using System;
using Code.Entities;
using Code.FSM;
using UnityEngine;

namespace Code.FSM
{
    public class FSMEntity : Entity
    {
        [SerializeField] private StateSO[] states;
        [field: SerializeField] public string StartState { get; set; } = "IDLE";

        private EntityStateMachine _stateMachine;
        
        protected override void InitComponents()
        {
            base.InitComponents();
            
            _stateMachine = new EntityStateMachine(this, states);
        }

        protected virtual void Start()
        {
            _stateMachine.ChangeState(StartState);
        }

        protected virtual void Update()
        {
            _stateMachine.UpdateStateMachine();
        }
        
        public void ChangeState(string newStateName, bool forced = false) 
            => _stateMachine.ChangeState(newStateName, forced);
    }
}