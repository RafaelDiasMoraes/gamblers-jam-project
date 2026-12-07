using System;
using UnityEngine;

namespace Game.Scripts.GamePlay.TaskManager
{
    public class GameTaskManager : MonoBehaviour
    {
        [SerializeField] [Range(0f, 11f)] private int minClockValue = 1;
        [SerializeField] [Range(0f, 11f)] private int maxClockValue = 11;
        public static GameTaskManager Instance;
        public Action<int> OnCPUClockUpdate;
        public Action<int> OnMemoryClockUpdate;
        public int CurrentCPUClockValue { get; private set; } = 5;
        public int CurrentMemoryClockValue { get; private set; } = 5;
        public int ClockAmount => maxClockValue - minClockValue;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(transform);
                throw new Exception("GameOverclockManager has already been initialized!");
            }

            Instance = this;
        }

        public void SetNewCPUClockValue(int value)
        {
            int newValue = Math.Clamp(value, minClockValue, maxClockValue);
            if (newValue == CurrentCPUClockValue)
            {
                return;
            }
            CurrentCPUClockValue = newValue;
            OnCPUClockUpdate?.Invoke(CurrentCPUClockValue);
        }

        public void SetNewMemoryClockValue(int value)
        {
            int newValue = Math.Clamp(value, minClockValue, maxClockValue);
            if (newValue == CurrentMemoryClockValue)
            {
                return;
            }
            CurrentMemoryClockValue = newValue;
            OnMemoryClockUpdate?.Invoke(CurrentMemoryClockValue);
            
        }
    }
}