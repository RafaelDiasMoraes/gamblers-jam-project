using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.GamePlay.Inventory.Component
{
    public class InventoryItem : MonoBehaviour
    {
        [SerializeField] private Image image;
        [SerializeField] private TextMeshProUGUI itemNameText;
        [SerializeField] private Button button;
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
            itemNameText.text = "";
            _onClick = null;
        }

        public void SetDisabledItem()
        {
            
        }

        public void SetItem(Sprite sprite, string itemName, Action onClick = null)
        {
            image.sprite = sprite;
            itemNameText.text = itemName;
            _onClick = onClick;
        }
    }
}