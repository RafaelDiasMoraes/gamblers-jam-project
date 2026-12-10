using System;
using System.Collections;
using System.Linq;
using Game.Scripts.Core;
using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    public static GameplayManager Instance;

    [SerializeField]
    private float DelayToIncrementStage = 30;

    public event Action<int> OnStageChanged;

    public event Action<EnemyCharacterController> OnEnemyTakeDamage;
    
    public int Stage { get; private set; }
    public SimpleSnowflakeIdGenerator IdGenerator { get; private set; } = new ();
    public bool IsPaused { get; private set; } = false;

    private float StageTimerCount = 0;
    private bool _isInitialized = false;
    private void Awake()
    {
        Instance = this;
    }

    public void Initialize()
    {
        SoundManager.Instance.PlayMusic();
        Reset();
    }

    private IEnumerator InitializationRoutine()
    {
        yield return null;
        
        IsPaused = true;

        yield return new WaitForSeconds(3);
        
        IsPaused = false;
        _isInitialized = true;
    }

    public void Reset()
    {
        Stage = 0;
        StageTimerCount = 0;
        
       var resetComponents = FindObjectsByType<MonoBehaviour>().Select(item => item.GetComponent<IResetComponent>());
       foreach (var reset in resetComponents)
       {
           reset?.Reset();
       }

       StartCoroutine(InitializationRoutine());
    }
    void Update()
    {
        if (!_isInitialized)
        {
            return;
        }
        
        StageTimerCount += Time.deltaTime;
        if (StageTimerCount >= DelayToIncrementStage)
        {
            StageTimerCount = 0;
            Stage++;
            Debug.Log($"Stage: {Stage}");
            OnStageChanged?.Invoke(Stage);
        }
    }

    public void OnPlayerDeath()
    {
        IsPaused = true;
        StartCoroutine(BasicUIManager.Instance.GetUI<DeathUI>().Open());
    }

    public void TriggerOnEnemyTakeDamage(EnemyCharacterController enemyCharacterController)
    {
        OnEnemyTakeDamage?.Invoke(enemyCharacterController);
    }
}
