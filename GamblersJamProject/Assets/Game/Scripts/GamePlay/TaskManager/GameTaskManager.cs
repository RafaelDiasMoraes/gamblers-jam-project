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
        public float CurrentCpuSpeedCoefficient => cpuSpeedCoefficients[CurrentCPUClockValue];
        public float CurrentCpuSpeedFrameTime => CurrentCpuSpeedCoefficient / 60;
        
        [SerializeField] 
        private float[] cpuSpeedCoefficients = { 16, 8, 4, 2, 1.44f, 1, 1.05f, 1.1f, 1.2f, 1.4f, 1.8f, 2.6f };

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