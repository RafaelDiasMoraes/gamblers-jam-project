using Game.Scripts.Core;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Game.Scripts.GamePlay.CharacterControllers
{
    public class CustomPlayerInputManager
    {
        private static CustomPlayerInputManager _instance;
        public PlayerInputActions PlayerInputActions { get; }

        private CustomPlayerInputManager()
        {
            PlayerInputActions = new PlayerInputActions();
            PlayerInputActions.Enable();
        }

        public static CustomPlayerInputManager Instance
        {
            get
            {
                _instance ??= new CustomPlayerInputManager();

                return _instance;
            }
        }
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            _instance = null;
        }
    }
}