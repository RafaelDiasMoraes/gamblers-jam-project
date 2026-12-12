using System;
using System.Collections;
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
            yield return base.Open();
            if (_hasPausedGame)
            {
                _hasPausedGame = false;
                GameplayManager.Instance.IsPaused = false;
            }
        }

        public override IEnumerator Close()
        {
            _hasPausedGame = true;
            GameplayManager.Instance.IsPaused = true;
            return base.Close();
        }

        public RawImage RawImage { get { return rawImage; } }
    }
}