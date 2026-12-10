using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Scripts.GamePlay.Drop.UI
{
    public class DropItemElement : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI descriptionText;
        [SerializeField] private TextMeshProUGUI levelInfo;
        [SerializeField] private Image iconImage;
        [SerializeField] private Button chooseButton;
        [SerializeField] private DropItemGlitchEffect glitchEffect;

        private Action _onChoose;

        private void Awake()
        {
            chooseButton.onClick.AddListener(HandleOnChoose);
        }

        private void HandleOnChoose()
        {
            _onChoose?.Invoke();
            _onChoose = null;
        }

        public void SetData(DropItem dropItem, Action onChoose, bool isGlitch = false)
        {
            nameText.text = dropItem.ItemName;
            descriptionText.text = dropItem.DropDescription;
            levelInfo.text = dropItem.LevelText;
            iconImage.sprite = dropItem.Sprite;
            _onChoose = onChoose;
            if (isGlitch)
            {
                glitchEffect.ApplyGlitchEffect();
            }
            else
            {
                glitchEffect.RemoveGlitchEffect();
            }
        }
    }
}