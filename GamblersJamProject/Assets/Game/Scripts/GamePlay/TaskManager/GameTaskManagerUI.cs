using System;
using System.Collections;
using Game.Scripts.GamePlay.TaskManager.Components;
using UnityEngine;

namespace Game.Scripts.GamePlay.TaskManager
{
    public class GameTaskManagerUI : MonoBaseUI
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private DialComponent cpuDial;
        [SerializeField] private DialComponent memoryDial;
        

        public override IEnumerator Open()
        {
            yield return base.Open();
            cpuDial.OnDialFinished += HandleCPUDialFinished;
            memoryDial.OnDialFinished += HandleMemoryDialFinished;
            cpuDial.Initialize(GameTaskManager.Instance.ClockAmount, canvas);
            memoryDial.Initialize(GameTaskManager.Instance.ClockAmount, canvas);
        }

        public override IEnumerator Close()
        {
            OnClose();
            return base.Close();
        }

        private void OnClose()
        {
            cpuDial.OnDialFinished -= HandleCPUDialFinished;
            memoryDial.OnDialFinished -= HandleMemoryDialFinished;
        }

        private void OnDestroy()
        {
            OnClose();
        }

        private void HandleCPUDialFinished(int newValue)
        {
            GameTaskManager.Instance.SetNewCPUClockValue(newValue);
        }

        private void HandleMemoryDialFinished(int newValue)
        {
            GameTaskManager.Instance.SetNewMemoryClockValue(newValue);
        }
    }
}