using System;
using DG.Tweening;
using Game.Scripts.GamePlay.CharacterControllers;
using Game.Scripts.GamePlay.Sound;
using Game.Scripts.GamePlay.TaskManager;
using UnityEngine;

namespace Game.Scripts.Core
{
    public class SoundManager : MonoBehaviour
    {
        [SerializeField] private AudioSource music;
        [SerializeField] private RandomAudioSource footsteps;

        private const string VolumeKey =  nameof(VolumeKey);
        private const string MuteKey =  nameof(MuteKey);
       
        public static SoundManager Instance { get; private set; }

        public float Volume
        {
            get => _volume;
            set
            {
                music.volume = value; 
                _volume = value;
                PlayerPrefs.SetFloat(VolumeKey, value);
            }
        }
        
        public bool Mute 
        { 
            get => music.mute;
            set
            {
                music.mute = value;
                PlayerPrefs.SetString(MuteKey, value.ToString());
            }
        }

        public float Pitch
        {
            get
            {
                var clockRaw = GameTaskManager.Instance.CurrentCPUClockValue;
                int clock = Mathf.Clamp(clockRaw, 0, 10);

                var pitch = Mathf.Lerp(0.700f, 1.3f, clock / 10f);
                var extraPitch = 0.1f;
                return pitch + (clockRaw > 10 ? extraPitch : 0);
            }
        }
        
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

            if (PlayerPrefs.HasKey(VolumeKey))
            {
                Volume = PlayerPrefs.GetFloat(VolumeKey);
            }

            if (PlayerPrefs.HasKey(MuteKey))
            {
                Mute = Boolean.Parse(PlayerPrefs.GetString(MuteKey));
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

        public void PlayFootsteps(Vector2 inputDirection)
        {
            if (inputDirection.magnitude > 0)
            {
                footsteps.Play();
            }
            else
            {
                footsteps.Stop();
            }
        }

        public void PlayMusic()
        {
            music.volume = 0;
            music.Play();
            DOTween.To(() => music.volume, x => music.volume = x, Volume, 0.4f)
                .SetEase(Ease.InOutCubic)
                .Play();
        }

        public void StopMusic()
        {
            music.Stop();
        }
        
        private void OnClockUpdate(int _)
        {
            music.pitch = Pitch;
            footsteps.Pitch = Pitch;
        }
    }
}