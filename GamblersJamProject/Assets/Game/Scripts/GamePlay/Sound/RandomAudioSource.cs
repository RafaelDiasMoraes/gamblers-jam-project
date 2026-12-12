using DG.Tweening;
using Game.Scripts.Core;
using UnityEngine;

namespace Game.Scripts.GamePlay.Sound
{
    public class RandomAudioSource : MonoBehaviour
    {
        [SerializeField] public AudioClip[] clips;
        [SerializeField] public float silenceBetweenClipsSeconds;
        [SerializeField] public float pitchVariance = 0.05f;
        [SerializeField, Range(0, 1)] public float volumeCoefficient;

        public AudioSource AudioSource { get; private set; }

        private bool _play;
        private float _silenceTime;
        private float _pitch;
        
        public float Pitch
        {
            get => AudioSource.pitch;
            set => _pitch = value;
        }

        private void Awake()
        {
            var audioSource = gameObject.AddComponent<AudioSource>();
            
            audioSource.playOnAwake = false;
            
            AudioSource = audioSource;
            
            _pitch = AudioSource.pitch;
        }

        private void Update()
        {
            if (!_play)
            {
                return;
            }
            
            if (AudioSource.clip == null)
            {
                PickRandomClip();
                AudioSource.Play();
                return;
            }

            if (AudioSource.isPlaying)
            {
                return;
            }

            if (!AudioSource.isPlaying && _silenceTime < silenceBetweenClipsSeconds * (1 - (Pitch - 1)))
            {
                _silenceTime += Time.deltaTime;
                return;
            }

            _silenceTime = 0;
            
            PickRandomClip();
            AudioSource.Play();
        }
        
        private void PickRandomClip()
        {
            var clip = clips[Random.Range(0, clips.Length)];
            AudioSource.clip = clip;
            AudioSource.pitch = Random.Range(_pitch - pitchVariance, _pitch + pitchVariance);
        }

        public void Play()
        {
            if (!_play)
            {
                AudioSource.volume = 0;
                gameObject.transform.DOKill();
                DOTween.To(() => AudioSource.volume, x => AudioSource.volume = x, SoundManager.Instance.Volume * volumeCoefficient, 0.4f)
                    .SetEase(Ease.InOutCubic)
                    .Play()
                    .SetTarget(gameObject)
                    .SetLink(gameObject);
            }
            
            _play = true;
        }

        public void Stop()
        {
            if (_play)
            {
                gameObject.transform.DOKill();
                DOTween.To(() => AudioSource.volume, x => AudioSource.volume = x, 0, 0.4f)
                    .SetEase(Ease.InOutCubic)
                    .Play()
                    .SetLink(gameObject)
                    .SetTarget(gameObject)
                    .OnComplete(() => AudioSource.Stop());
            }
            
            _play = false;
        }
    }
}