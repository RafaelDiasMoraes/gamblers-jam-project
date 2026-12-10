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
        [SerializeField] private TextMeshProUGUI levelText;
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
            levelText.gameObject.SetActive(false);
            _onClick = null;
        }

        public void SetDisabledItem()
        {
            disabledImage.SetActive(true);
            levelText.gameObject.SetActive(false);
        }

        public void SetItem(Sprite sprite, int itemLevel, Action onClick = null)
        {
            image.sprite = sprite;
            levelText.gameObject.SetActive(true);
            levelText.text = (1 + itemLevel).ToString();
            disabledImage.SetActive(false);
            _onClick = onClick;
        }
    }
}