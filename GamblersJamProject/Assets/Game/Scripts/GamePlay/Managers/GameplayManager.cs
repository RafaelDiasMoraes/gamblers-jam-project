using System;
using Game.Scripts.Core;
using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    public static GameplayManager Instance;

    [SerializeField]
    private float DelayToIncrementStage = 30;

    public event Action<int> OnStageChanged;
    
    public int Stage { get; private set; }
    public SimpleSnowflakeIdGenerator IdGenerator { get; private set; } = new ();

    private float StageTimerCount = 0;
    private void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        StageTimerCount += Time.deltaTime;
        if (StageTimerCount >= DelayToIncrementStage)
        {
            StageTimerCount = 0;
            Stage++;
            Debug.Log($"Stage: {Stage}");
            OnStageChanged?.Invoke(Stage);
        }
    }
}
