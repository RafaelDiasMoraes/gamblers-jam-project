using DG.Tweening;
using UnityEngine;

namespace Game.Scripts.Core
{
    public class SoundManager : MonoBehaviour
    {
        [SerializeField] private AudioClip music;
        [SerializeField] private bool playOnAwake = false;
       
        public static SoundManager Instance { get; private set; }

        private AudioSource _musicAudioSource;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                return;
            }
            
            var audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.loop = true;
            audioSource.clip = music;

            _musicAudioSource = audioSource;

            if (playOnAwake)
            {
                PlayMusic();
            }
        }

        public void PlayMusic()
        {
            _musicAudioSource.volume = 0;
            _musicAudioSource.Play();
            DOTween.To(() => _musicAudioSource.volume, x => _musicAudioSource.volume = x, 1, 0.4f)
                .SetEase(Ease.InOutCubic)
                .Play();
        }

        public void StopMusic()
        {
            _musicAudioSource.Stop();
        }
    }
}