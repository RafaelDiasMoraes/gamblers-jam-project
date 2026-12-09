using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Scripts.GamePlay
{
    public class SpriteProvider : MonoBehaviour
    {
        private Dictionary<string, Sprite> _sprites = new();

        public static SpriteProvider Instance;
        
        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(transform);
                throw new Exception("GameOverclockManager has already been initialized!");
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            foreach (Sprite sprite in _sprites.Values)
            {
                Destroy(sprite);
            }
            _sprites.Clear();
        }

        public async UniTask<Sprite> RequestSprite(string address, CancellationToken token = default)
        {
            if (_sprites.TryGetValue(address, out Sprite sprite))
            {
                return sprite;
            }
            Object requestSprite = await Resources.LoadAsync<Sprite>(address);
            if (requestSprite is not Sprite spriteResult)
            {
                Debug.LogError(address + " is not a sprite!");
                return null;
            }
            _sprites.TryAdd(address, spriteResult);
            return spriteResult;
        }

        public void RequestSpriteCallback(string address, Action<Sprite> callback)
        {
            UniTask.Void(async () =>
            {
                Sprite spriteResult = await RequestSprite(address, CancellationToken.None);
                callback?.Invoke(spriteResult);
            });
        }
    }
}