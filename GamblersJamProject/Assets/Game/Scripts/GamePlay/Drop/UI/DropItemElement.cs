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
        [SerializeField] private Image iconImage;
        [SerializeField] private Button chooseButton;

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

        public void SetData(DropItem dropItem, Action onChoose)
        {
            nameText.text = dropItem.ItemName;
            descriptionText.text = dropItem.DropDescription;
            iconImage.sprite = dropItem.Sprite;
            _onChoose = onChoose;
        }
    }
}