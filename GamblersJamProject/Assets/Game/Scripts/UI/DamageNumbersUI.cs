using System;
using System.Collections.Generic;
using System.Globalization;
using DG.Tweening;
using Game.Scripts.GamePlay.Damage;
using TMPro;
using UnityEngine;

namespace Game.Scripts.UI
{
    public class DamageNumbersUI : MonoBehaviour
    {
        [SerializeField] private RectTransform canvasRect;
        [SerializeField] private Camera gameCamera;
        [SerializeField] private TextMeshProUGUI damageNumbersPrefab;
        [SerializeField] private Gradient critTierDamageColors;
        
        private static readonly Stack<TextMeshProUGUI> DamageNumbersPool = new();

        private void OnDestroy()
        {
            DamageNumbersPool.Clear();
        }
        
        public void SpawnDamageNumber(Vector3 worldPosition, DamageResult damageResult)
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
            int critTier = damageResult.CritTier;
            int overCritTier = 0;
            if (critTier > 3)
            {
                overCritTier = critTier - 3;
                critTier = 3;
            }

            text.transform.localScale *= 1 + critTier * 0.15f;
            string overCritText = new ('!', overCritTier);
            text.color = critTierDamageColors.Evaluate(critTier/3f);
            text.SetText($"{damageResult.TotalDamage.ToString("0.##", CultureInfo.InvariantCulture)}{overCritText}");
            CreateDamageNumbersSequence(text, critTier).Play();
        }

        private void DespawnDamageNumber(TextMeshProUGUI damageNumber)
        {
            damageNumber.gameObject.SetActive(false);
            DamageNumbersPool.Push(damageNumber);
        }

        private Sequence CreateDamageNumbersSequence(TextMeshProUGUI text, int critTier)
        {
            var textRectTransform = text.rectTransform;
            float moveYPosition = textRectTransform.anchoredPosition.y + 80;
            var animationSequence = DOTween.Sequence(textRectTransform);
            animationSequence.Append(textRectTransform.DOAnchorPosY(moveYPosition, 0.35f).SetEase(Ease.OutCirc));
            float fadeDuration = 0.5f;
            if (critTier > 0)
            {
                fadeDuration += critTier * 0.1f;
                animationSequence.Join(text.transform.DOShakeRotation(0.2f, Vector3.forward * 5f, randomnessMode: ShakeRandomnessMode.Harmonic));
            }
            animationSequence.Join(text.DOFade(0, fadeDuration).SetEase(Ease.InExpo));

            animationSequence.Join(textRectTransform.DOAnchorPosY(moveYPosition - 20, 0.15f).SetEase(Ease.InCirc).SetDelay(0.35f));

            animationSequence.OnComplete(() => DespawnDamageNumber(text));
            return animationSequence;
        }
    }
}