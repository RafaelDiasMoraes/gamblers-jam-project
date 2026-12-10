using System;
using System.Collections.Generic;
using System.Globalization;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Game.Scripts.UI
{
    public class DamageNumbersUI : MonoBehaviour
    {
        [SerializeField] private RectTransform canvasRect;
        [SerializeField] private Camera gameCamera;
        [SerializeField] private TextMeshProUGUI damageNumbersPrefab;
        
        private static readonly Stack<TextMeshProUGUI> DamageNumbersPool = new();

        private void OnDestroy()
        {
            DamageNumbersPool.Clear();
        }
        
        public void SpawnDamageNumber(Vector3 worldPosition, float damage)
        {
            var screenPosition = gameCamera.WorldToScreenPoint(worldPosition + (Vector3.up));
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPosition, gameCamera,
                    out Vector2 localPoint))
            {
                return;
            }
            
            TextMeshProUGUI text;
            if (DamageNumbersPool.Count < 1)
            {
                text = Instantiate(damageNumbersPrefab, transform);
            }
            else
            {
                var textPoolObject = DamageNumbersPool.Pop();
                text = textPoolObject;
            }
            text.gameObject.SetActive(true);
            text.alpha = 1f;
            text.rectTransform.localPosition = localPoint;
            float distanceFromCamera = Vector3.Distance(worldPosition, gameCamera.transform.position);
            text.transform.localScale = Vector3.one * Mathf.Clamp(15 / distanceFromCamera, 0.5f, 1);
            text.SetText(damage.ToString("0.##", CultureInfo.InvariantCulture));
            CreateDamageNumbersSequence(text).Play();
        }

        private void DespawnDamageNumber(TextMeshProUGUI damageNumber)
        {
            damageNumber.gameObject.SetActive(false);
            DamageNumbersPool.Push(damageNumber);
        }

        private Sequence CreateDamageNumbersSequence(TextMeshProUGUI text)
        {
            var textRectTransform = text.rectTransform;
            float moveYPosition = textRectTransform.anchoredPosition.y + 80;
            var animationSequence = DOTween.Sequence(textRectTransform);
            animationSequence.Append(textRectTransform.DOAnchorPosY(moveYPosition, 0.35f).SetEase(Ease.OutCirc));
            animationSequence.Join(text.DOFade(0, 0.5f).SetEase(Ease.InExpo));
            animationSequence.Join(textRectTransform.DOAnchorPosY(moveYPosition - 20, 0.15f).SetEase(Ease.InCirc).SetDelay(0.35f));

            animationSequence.OnComplete(() => DespawnDamageNumber(text));
            return animationSequence;
        }
    }
}