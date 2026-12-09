using System;
using UnityEngine;

namespace Game.Scripts.GamePlay.Standalone
{
    public class StandaloneDisabler : MonoBehaviour
    {
        [SerializeField]
        private MonoBehaviour[] monoBehavioursToDisable;

        private void Awake()
        {
            if (monoBehavioursToDisable == null)
            {
                return;
            }
            foreach (MonoBehaviour monoBehaviour in monoBehavioursToDisable)
            {
                monoBehaviour.enabled = false;
            }
        }
    }
}