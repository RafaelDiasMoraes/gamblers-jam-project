using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Game.Scripts.GamePlay.Projectile;
using Game.Scripts.GamePlay.Sound;
using Game.Scripts.GamePlay.TaskManager;
using Game.Scripts.GamePlay.Weapons;
using UnityEngine;

namespace Game.Scripts.Core
{
    public class SoundManager : MonoBehaviour
    {
        [SerializeField] private AudioSource musicAudioSource;
        [SerializeField] private RandomAudioSource footstepsAudioSource;
        [SerializeField] private AudioSource projectileAudioSource;
        [SerializeField] private AudioSource weaponAudioSource;
        [SerializeField] private AudioSource playerDamageAudioSource;
        [SerializeField] private AudioSource endgameAudioSource;
        [SerializeField] private AudioSource victoryAudioSource;
        [SerializeField] private AudioSource pickupChestAudioSource;

        private const string VolumeKey =  nameof(VolumeKey);
        private const string MuteKey =  nameof(MuteKey);
       
        public static SoundManager Instance { get; private set; }

        public float Volume
        {
            get => _volume;
            set
            {
                _volume = value;
                PlayerPrefs.SetFloat(VolumeKey, value);
                AudioListener.volume = value;
            }
        }
        
        public bool Mute 
        { 
            get => AudioListener.pause;
            set
            {
                AudioListener.pause = value;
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
        
        private float _volume = 0.5f;
        private AudioSource _music;
        private RandomAudioSource _footsteps;
        private AudioListener _listener;
        private float _originalVolume;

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
            
            _music = Instantiate(musicAudioSource, gameObject.transform);
            _originalVolume = _music.volume;
            _footsteps = Instantiate(footstepsAudioSource, gameObject.transform);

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
            if (inputDirection.magnitude > 0 && !GameplayManager.Instance.IsPaused)
            {
                _footsteps.Play();
            }
            else
            {
                _footsteps.Stop();
            }
        }

        public void PlayMusic()
        {
            _music.volume = 0;
            _music.Play();
            DOTween.To(() => _music.volume, x => _music.volume = x, _originalVolume, 0.4f)
                .SetEase(Ease.InOutCubic)
                .Play();
        }

        public void StopMusic()
        {
            _music.Stop();
            DOTween.To(() => _music.volume, x => _music.volume = x, 0, 0.4f)
                .SetEase(Ease.InOutCubic)
                .Play();
        }
        
        private void OnClockUpdate(int _)
        {
            _music.pitch = Pitch;
            _footsteps.Pitch = Pitch;
        }

        public void PlayWeaponSound(Transform playerTransform, WeaponData weaponData)
        {
            var audioSource = Instantiate(weaponAudioSource, playerTransform);
            audioSource.clip = weaponData.onTriggerSfx;
            audioSource.pitch = Pitch;
            audioSource.Play();
            
            Destroy(audioSource.gameObject, audioSource.clip ? audioSource.clip.length : 0);
        }

        public void PlayProjectileHitSound(Transform projectileTransform, ProjectileData projectileData)
        {
            var audioSource = Instantiate(projectileAudioSource);
            audioSource.transform.position = projectileTransform.position;
            audioSource.clip = projectileData.onHitSfx;
            audioSource.pitch = Pitch;
            audioSource.Play();
            Destroy(audioSource.gameObject, audioSource.clip ? audioSource.clip.length : 0);
        }
        
        public void PlayPlayerDamageSound(Transform playerTransform)
        {
            var audioSource = Instantiate(playerDamageAudioSource);
            audioSource.transform.position = playerTransform.position;
            audioSource.pitch = Pitch;
            audioSource.Play();
            Destroy(audioSource.gameObject, audioSource.clip ? audioSource.clip.length : 0);
        }

        public void PlayEndGameSound()
        {
            var audioSource = Instantiate(endgameAudioSource);
            audioSource.pitch = Pitch;
            audioSource.Play();
            Destroy(audioSource.gameObject, audioSource.clip ? audioSource.clip.length : 0);
        }
        
        public void PlayVictorySound()
        {
            var audioSource = Instantiate(victoryAudioSource);
            audioSource.pitch = Pitch;
            audioSource.Play();
            Destroy(audioSource.gameObject, audioSource.clip ? audioSource.clip.length : 0);
        }
        
        public void PlayPickupChestSound()
        {
            var audioSource = Instantiate(pickupChestAudioSource);
            audioSource.pitch = Pitch;
            audioSource.Play();
            Destroy(audioSource.gameObject, audioSource.clip ? audioSource.clip.length : 0);
        }
    }
}