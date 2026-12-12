using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Game.Scripts.GamePlay.Sound
{
    public class DelayedPlayOnAwake : MonoBehaviour
    {
        [SerializeField] private float delaySeconds;
        [SerializeField] private AudioSource audioSource;

        private void Awake()
        {
            audioSource.playOnAwake = false;
            Play().Forget();
        }

        private async UniTaskVoid Play()
        {
            await UniTask.WaitForSeconds(delaySeconds);
            audioSource.Play();
        }
    }
}