using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Game.Scripts.GamePlay.Standalone
{
    public class StandaloneManager : MonoBehaviour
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

        private void Start()
        {
            LateStart().Forget();
        }
        
        private async UniTask LateStart()
        {
            await UniTask.WaitForEndOfFrame();
            GameplayManager.Instance.ResetGame(true);
        }
    }
}