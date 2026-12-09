using System;
using UnityEngine;

namespace Game.Scripts.GamePlay.TaskManager
{
    public class GameTaskManager : MonoBehaviour
    {
        [SerializeField] [Range(0, 20)]int clockAmount = 11;
        public static GameTaskManager Instance;
        public Action<int> OnCPUClockUpdate;
        public Action<int> OnMemoryClockUpdate;
        public int CurrentCPUClockValue { get; private set; } = 5;
        public int CurrentMemoryClockValue { get; private set; } = 5;
        public int ClockAmount => clockAmount;

        public float CurrentCpuSpeedCoefficient { get; private set; } = 1;
        public float HalfCurrentCpuSpeedCoefficient => CurrentCpuSpeedCoefficient / 2;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                throw new Exception("GameOverclockManager has already been initialized!");
            }

            Instance = this;
        }

        public void SetNewCPUClockValue(int value)
        {
            int newValue = Math.Clamp(value, 0, ClockAmount);
            if (newValue == CurrentCPUClockValue)
            {
                return;
            }
            CurrentCPUClockValue = newValue;
            CurrentCpuSpeedCoefficient = value switch
            {
                <5 => Mathf.Pow(2, 5 - value),
                5 => 1,
                >5 => Mathf.Pow(2, value - 5)
            };
            OnCPUClockUpdate?.Invoke(CurrentCPUClockValue);
        }

        public void SetNewMemoryClockValue(int value)
        {
            int newValue = Math.Clamp(value, 0, ClockAmount);
            if (newValue == CurrentMemoryClockValue)
            {
                return;
            }
            CurrentMemoryClockValue = newValue;
            OnMemoryClockUpdate?.Invoke(CurrentMemoryClockValue);
            
        }

#if UNITY_EDITOR

        [ContextMenu("Increase Memory Clock in One")]
        public void IncreaseMemoryClock()
        {
            SetNewMemoryClockValue(CurrentMemoryClockValue + 1);
        }
        
        [ContextMenu("Decrease Memory Clock in One")]
        public void DecreaseMemoryClock()
        {
            SetNewMemoryClockValue(CurrentMemoryClockValue - 1);
        }
#endif
    }
}