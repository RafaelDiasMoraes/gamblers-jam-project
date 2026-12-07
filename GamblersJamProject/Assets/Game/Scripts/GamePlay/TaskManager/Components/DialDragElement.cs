using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.Scripts.GamePlay.TaskManager.Components
{
    public class DialDragElement : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
    {
        private Transform _pivotPoint;
        private Vector2 _minMaxZRotation;
        public event Action<float> OnDialChanged;
        public event Action<float> OnDialFinished;
        private float _initialZRotation;
        private float _angleStepAmount;

        public void Initialize(Transform pivotPoint, Vector2 minMaxZRotation, float angleStepAmount)
        {
            _pivotPoint = pivotPoint;
            _minMaxZRotation = minMaxZRotation;
            _angleStepAmount = angleStepAmount;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            _initialZRotation = GetZRotation(transform.position);
        }
        public void OnDrag(PointerEventData eventData)
        {
            float newAngle = GetZRotation(eventData.position);
            if (Mathf.Approximately(_initialZRotation, newAngle))
            {
                return;
            }
            OnDialChanged?.Invoke(newAngle);
        }
        
        public void OnEndDrag(PointerEventData eventData)
        {
            float newAngle = GetZRotation(eventData.position);
            if (Mathf.Approximately(_initialZRotation, newAngle))
            {
                return;
            }
            OnDialFinished?.Invoke(newAngle);
        }

        private float GetZRotation(Vector3 position)
        {
            Vector2 direction = position - _pivotPoint.position;
            float angle = Vector2.SignedAngle(Vector2.up, direction);
            Debug.Log(angle);
            if (angle % _angleStepAmount != 0)
            {
                int steppedAngle = Mathf.RoundToInt(angle / _angleStepAmount);
                Debug.Log($"stepped angle {steppedAngle} not rounded : {angle / _angleStepAmount}");
                angle = _angleStepAmount * steppedAngle;
            }
            return Mathf.Clamp(angle, _minMaxZRotation.x, _minMaxZRotation.y);
        }
    }
}