using System;
using System.Collections;
using Game.Scripts.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI
{
    public class GameWindowUI : MonoBaseUI
    {
        [SerializeField] private RawImage rawImage;
        [SerializeField] private Button closeMenu;
        private bool _hasPausedGame = false;

        private void Awake()
        {
            closeMenu.onClick.AddListener(() => StartCoroutine(Close()));
        }

        public override IEnumerator Open()
        {
            if (_hasPausedGame)
            {
                SoundManager.Instance.PlayMusic();
                _hasPausedGame = false;
                GameplayManager.Instance.ResetGame();
            }
            yield return base.Open();
        }

        public override IEnumerator Close()
        {
            SoundManager.Instance.StopMusic();
            _hasPausedGame = true;
            GameplayManager.Instance.IsPaused = true;
            return base.Close();
        }

        public RawImage RawImage { get { return rawImage; } }
    }
}