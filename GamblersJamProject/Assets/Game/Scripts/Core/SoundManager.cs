using System;
using DG.Tweening;
using Game.Scripts.GamePlay.TaskManager;
using UnityEngine;

namespace Game.Scripts.Core
{
    public class SoundManager : MonoBehaviour
    {
        [SerializeField] private AudioClip music;
        [SerializeField] private bool playOnAwake = false;

        private const string VolumeKey =  nameof(VolumeKey);
        private const string MuteKey =  nameof(MuteKey);
       
        public static SoundManager Instance { get; private set; }

        public float Volume
        {
            get => _volume;
            set
            {
                _musicAudioSource.volume = value; 
                _volume = value;
                PlayerPrefs.SetFloat(VolumeKey, value);
            }
        }
        
        public bool Mute 
        { 
            get => _musicAudioSource.mute;
            set
            {
                _musicAudioSource.mute = value;
                PlayerPrefs.SetString(MuteKey, value.ToString());
            }
        }

        private AudioSource _musicAudioSource;
        private float _volume = 0.8f;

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

            if (PlayerPrefs.HasKey(VolumeKey))
            {
                Volume = PlayerPrefs.GetFloat(VolumeKey);
            }

            if (PlayerPrefs.HasKey(MuteKey))
            {
                Mute = Boolean.Parse(PlayerPrefs.GetString(MuteKey));
            }
            
            if (playOnAwake)
            {
                PlayMusic();
            }
        }

        private void Start()
        {
            if (Instance != this)
            {
                return;
            }
            
            GameTaskManager.Instance.OnCPUClockUpdate += OnClockUpdate;
        }

        public void PlayMusic()
        {
            _musicAudioSource.volume = 0;
            _musicAudioSource.Play();
            DOTween.To(() => _musicAudioSource.volume, x => _musicAudioSource.volume = x, Volume, 0.4f)
                .SetEase(Ease.InOutCubic)
                .Play();
        }

        public void StopMusic()
        {
            _musicAudioSource.Stop();
        }
        
        private void OnClockUpdate(int clockRaw)
        {
            int clock = Mathf.Clamp(clockRaw, 0, 10);

            var pitch = Mathf.Lerp(0.700f, 1.3f, clock / 10f);
            var extraPitch = 0.1f;
            _musicAudioSource.pitch = pitch + (clockRaw > 10 ? extraPitch : 0);
        }
    }
}