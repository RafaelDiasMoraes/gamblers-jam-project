using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.GamePlay.Inventory.Component
{
    public class InventoryItem : MonoBehaviour
    {
        [SerializeField] private Image image;
        [SerializeField] private Button button;
        [SerializeField] private GameObject disabledImage;
        private Action _onClick;

        private void Awake()
        {
            button.onClick.AddListener(HandleOnClick);
        }

        private void OnDestroy()
        {
            button.onClick.RemoveAllListeners();
        }

        private void HandleOnClick()
        {
            _onClick?.Invoke();
        }

        public void SetEmptyItem()
        {
            image.sprite = null;
            _onClick = null;
        }

        public void SetDisabledItem()
        {
            disabledImage.SetActive(true);
        }

        public void SetItem(Sprite sprite, string itemName, Action onClick = null)
        {
            image.sprite = sprite;
            _onClick = onClick;
            disabledImage.SetActive(false);
        }
    }
}