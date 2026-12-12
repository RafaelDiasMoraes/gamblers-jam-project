using System;
using System.Globalization;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Game.Scripts.GamePlay.TaskManager.Components
{
    public class DialComponent : MonoBehaviour
    {
        [SerializeField] private DialValueComponent dialValuePrefab;
        [SerializeField] private Transform dialValueRoot;
        [SerializeField] private Transform dialRoot;
        [SerializeField] private DialDragElement dragElement;
        [SerializeField] private Vector2 minMaxZRotation;
        [SerializeField] private Vector2 dialMinMaxValues;
        [SerializeField] private Image progressBar;
        [SerializeField] private TextMeshProUGUI progressBarText;
        [SerializeField] private string progressBarTextFormat;
        [SerializeField] private Color normalUsageColor;
        [SerializeField] private Color overclockedUsageColor;
        private CancellationTokenSource _progressVariationAnimationCts = new CancellationTokenSource();
        
        public event Action<int> OnDialFinished;

        private int _stepAmount;
        private float _angleStepAmount;
        private float _previousDragRotation = -1;
        public void Initialize(int stepAmount, Canvas canvas)
        {
            _stepAmount = stepAmount;
            _angleStepAmount = (Mathf.Abs(minMaxZRotation.x) + Mathf.Abs(minMaxZRotation.y)) / stepAmount;
            dragElement.Initialize(dialRoot, minMaxZRotation, _angleStepAmount, canvas);
            dragElement.OnDialStarted += HandleOnDialStarted;
            dragElement.OnDialChanged += HandleOnDialChanged;
            dragElement.OnDialFinished += HandleOnDialFinished;
            UpdateDial(0);
            CreateValues();
        }

        private void CreateValues()
        {
            for (int i = 0; i <= _stepAmount; i++)
            {
                DialValueComponent dialValue = Instantiate(dialValuePrefab, dialValueRoot);
                float step = i/(float)_stepAmount;
                float angle = Mathf.Lerp(minMaxZRotation.y, minMaxZRotation.x, step);
                dialValue.transform.localEulerAngles = new Vector3(0, 0, angle);
                dialValue.SetText(i.ToString(), angle * -1);
            }
        }

        private void OnDestroy()
        {
            dragElement.OnDialChanged -= HandleOnDialChanged;
            dragElement.OnDialFinished -= HandleOnDialFinished;
            _progressVariationAnimationCts?.Cancel();
            _progressVariationAnimationCts = null;
        }

        private void HandleOnDialFinished(float angle)
        {
            UpdateDial(angle);
        }
        
        private void HandleOnDialStarted(float angle)
        {
            _previousDragRotation = angle;
        }

        private void HandleOnDialChanged(float angle)
        {
            dialRoot.localEulerAngles = new Vector3(0, 0, angle);
        }

        private void UpdateDial(float angle)
        {
            dialRoot.localEulerAngles = new Vector3(0, 0, angle);
            if (Mathf.Approximately(_previousDragRotation, angle))
            {
                return;
            }
            float normalizedValue = (angle - minMaxZRotation.y) / (minMaxZRotation.x - minMaxZRotation.y);
            
            OnDialFinished?.Invoke(Mathf.RoundToInt(normalizedValue * _stepAmount));
            _progressVariationAnimationCts?.Cancel();
            _progressVariationAnimationCts = new CancellationTokenSource();
            float variationRange = 1f / (_stepAmount*5);
            PlayVariationAnimation(normalizedValue, variationRange, _progressVariationAnimationCts.Token).Forget();
        }

        private async UniTask PlayVariationAnimation(float startingValue, float variationRange, CancellationToken token)
        {
            float barNormalizedValue = startingValue / (_stepAmount - 1) * _stepAmount;
            progressBar.color = barNormalizedValue > 1 ? overclockedUsageColor : normalUsageColor;
            progressBar.fillAmount = barNormalizedValue;
            
            float dialViewValue = Mathf.Lerp(dialMinMaxValues.x, dialMinMaxValues.y, startingValue);
            progressBarText.color = barNormalizedValue > 1 ? overclockedUsageColor : normalUsageColor;
            progressBarText.text = string.Format(CultureInfo.InvariantCulture, progressBarTextFormat, (int)dialViewValue);
            float minVariationRange = Mathf.Max(0, startingValue - variationRange);
            float maxVariationRange = Mathf.Min(1, startingValue + variationRange);
            while (!token.IsCancellationRequested)
            {
                float newNormalizedValue =  Random.Range(minVariationRange, maxVariationRange);
                float newDialValue = Mathf.Lerp(dialMinMaxValues.x, dialMinMaxValues.y, newNormalizedValue);
                progressBarText.text = string.Format(CultureInfo.InvariantCulture, progressBarTextFormat, (int)newDialValue);
                newNormalizedValue = newNormalizedValue / (_stepAmount - 1) * _stepAmount;
                progressBar.fillAmount = newNormalizedValue;
                await UniTask.WaitForSeconds(0.3f, true, cancellationToken: token);
            }
            progressBar.fillAmount = barNormalizedValue;
            progressBarText.text = string.Format(CultureInfo.InvariantCulture, progressBarTextFormat, dialViewValue);
        }
    }
}