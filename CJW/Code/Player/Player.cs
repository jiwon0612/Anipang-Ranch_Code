using System;
using Code.FSM;
using UnityEngine;

namespace Code.Player
{
    public class Player : FSMEntity
    {
        [field: SerializeField] public PlayerInputSO Input { get; private set; }

        private void OnDestroy()
        {
            Input.ClearAction();
        }
    }
}