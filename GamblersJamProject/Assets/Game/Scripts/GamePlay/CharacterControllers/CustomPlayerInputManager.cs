using System;
using Game.Scripts.Core;
using UnityEngine;

namespace Game.Scripts.GamePlay.CharacterControllers
{
    public class CustomPlayerInputManager : MonoBehaviour
    {
        public PlayerInputActions PlayerInputActions {get; private set;}

        private void Awake()
        {
            PlayerInputActions = new PlayerInputActions();
            PlayerInputActions.Enable();
        }
    }
}