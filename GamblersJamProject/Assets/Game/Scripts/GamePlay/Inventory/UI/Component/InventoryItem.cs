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
        [SerializeField] private Image cooldownImageFill;
        [SerializeField] private TextMeshProUGUI cooldownText;
        [SerializeField] private Gradient progressGradient;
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
            cooldownImageFill.gameObject.SetActive(false);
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
            disabledImage.SetActive(false);
            cooldownImageFill.gameObject.SetActive(false);
            SetData(itemLevel);
            _onClick = onClick;
        }

        public void SetData(int itemLevel)
        {
            levelText.text = (1 + itemLevel).ToString();
        }

        public void SetCooldown(int current, int max)
        {
            if (max == 0)
            {
                cooldownText.text = string.Empty;
                cooldownImageFill.color = progressGradient.Evaluate(1);
                cooldownImageFill.fillAmount = 1;
            }
            else
            {
                int downCount = max - current;
                cooldownText.text = current == 0 ? string.Empty : current.ToString();
                float progress = downCount/(float)max;
                cooldownImageFill.fillAmount = progress;
                cooldownImageFill.color = progressGradient.Evaluate(progress);
            }
            cooldownImageFill.gameObject.SetActive(true);
        }
    }
}