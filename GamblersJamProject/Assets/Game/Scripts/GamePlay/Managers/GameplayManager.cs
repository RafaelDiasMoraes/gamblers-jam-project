using System;
using System.Collections;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Game.Scripts.Core;
using Game.Scripts.GamePlay.TaskManager;
using Game.Scripts.UI;
using Unity.Cinemachine;
using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    private readonly string _personalDurationKey = "PersonalDuration";
    private readonly string _personalScoreKey = "PersonalScore";
    public static GameplayManager Instance;
    
    [SerializeField] private CinemachineFollow cinemachineFollow;
    [SerializeField] private Vector3 cinemachineFollowDefaultOffset;
    [SerializeField] private Vector3 cinemachineFollowBossOffset;

    [SerializeField]
    private float DelayToIncrementStage = 30;
    [SerializeField]
    private float BossStageGameTimeInSeconds = 900;
    [SerializeField]
    public float GlitchedBossScoreThreshold = 2500;

    public event Action<int> OnStageChanged;

    public event Action<EnemyCharacterController> OnEnemyTakeDamage;
    public event Action<EnemyCharacterController> OnEnemyDied;
    public event Action GameStarted;
    
    public int Stage { get; private set; }
    public float GlitchScore { get; private set; } = 0;
    public int Score { get; private set; }
    public bool BossStage => _totalGameTime >= BossStageGameTimeInSeconds;
    public bool GlitchedBossStage { get; private set; } = false;
    public float TimeUntilBossStage => BossStageGameTimeInSeconds - _totalGameTime;
    public float GlitchedTime => _totalGameTime - BossStageGameTimeInSeconds;
    public float TotalGameTime
    {
        get => _totalGameTime;
        
    #if UNITY_EDITOR
        set => _totalGameTime = value;
    #endif
        
    }

    public SimpleSnowflakeIdGenerator IdGenerator { get; private set; } = new ();
    public int PersonalScore => (int)_personalScore;
    private float _personalDuration, _personalScore;

    public bool IsPaused
    {
        get => _pauseCount > 0; 
        set => _pauseCount = value ? _pauseCount + 1 : Mathf.Max(_pauseCount -1, 0);
    }
    
    private int _pauseCount = 0;

    private bool _bossStageStarted = false;
    private float _totalGameTime = 0;
    private float StageTimerCount = 0;
    private bool _isInitialized = false;

    private void Awake()
    {
        Instance = this;
    }

    public void Initialize()
    {
        _personalDuration = PlayerPrefs.GetFloat(_personalDurationKey, 0f);
        _personalScore = PlayerPrefs.GetFloat(_personalScoreKey, 0f);
        ResetGame();
    }

    private IEnumerator InitializationRoutine()
    {
        yield return null;

        GameplayHUD gameplayHUD = BasicUIManager.Instance.GetUI<GameplayHUD>();
        yield return gameplayHUD.Close();
        IsPaused = true;
        GameplayMessageUI messageUI = BasicUIManager.Instance.GetUI<GameplayMessageUI>();
        yield return messageUI.ShowMessage("SURVIVE", 1.5f, .5f, new Vector2(0, 100f), 200, Color.darkRed);
        
        _pauseCount = 0;
        
        _isInitialized = true;
        GameStarted?.Invoke();
    }

    public void ResetGame(bool skipInitializationRoutine = false)
    {
        Stage = 1;
        StageTimerCount = 0;
        _totalGameTime = 0;
        GlitchScore = 0;
        Score = 0;
        GlitchedBossStage = false;
        StartCoroutine(BasicUIManager.Instance.GetUI<PauseUI>().Close());
        StartCoroutine(BasicUIManager.Instance.GetUI<GameplayMessageUI>().Close());
        StartCoroutine(BasicUIManager.Instance.GetUI<EndGameUI>().Close());

        _bossStageStarted = false;
        cinemachineFollow.FollowOffset = cinemachineFollowDefaultOffset;
        
       var resetComponents = FindObjectsByType<MonoBehaviour>().Select(item => item as IResetComponent);
       foreach (var reset in resetComponents)
       {
           reset?.ResetComponent();
       }

       if (skipInitializationRoutine)
       {
           IsPaused = false;
           _isInitialized = true;
           return;
       }

       StartCoroutine(InitializationRoutine());
    }
    void Update()
    {
        if (!_isInitialized)
        {
            return;
        }

        if (!IsPaused)
        {
            bool glitchedSpeed = GameTaskManager.Instance.CurrentCPUClockValue > 5;
            float overclockTimeModifier = glitchedSpeed
                ? GameTaskManager.Instance.CurrentCpuSpeedCoefficient
                : 1f;
            _totalGameTime += Time.deltaTime;
            if (glitchedSpeed)
            {
                AddGlitchScore(Time.deltaTime * overclockTimeModifier);
            }
            StageTimerCount += Time.deltaTime * overclockTimeModifier;
            if (StageTimerCount >= DelayToIncrementStage)
            {
                StageTimerCount = 0;
                Stage++;
                Debug.Log($"Stage: {Stage}");
                OnStageChanged?.Invoke(Stage);
            }

            if (!_bossStageStarted && _totalGameTime >= BossStageGameTimeInSeconds)
            {
                _bossStageStarted = true;
                GameplayMessageUI messageUI = BasicUIManager.Instance.GetUI<GameplayMessageUI>();
                float normalDuration = GlitchedBossStage ? 0 : 1;
                float glitchedDuration = GlitchedBossStage ? 1 : 0;
                StartCoroutine(messageUI.ShowMessage("BOSS INCOMING", normalDuration, glitchedDuration, 
                    new Vector2(0, 200f), 150, Color.darkRed));
                DOTween.To(() => cinemachineFollow.FollowOffset, x => cinemachineFollow.FollowOffset = x,
                        cinemachineFollowBossOffset, 1)
                    .SetEase(Ease.InOutQuad);
            }
        }
    }

    public void OnPlayerDeath()
    {
        IsPaused = true;
        EndGameUI endGameUI = BasicUIManager.Instance.GetUI<EndGameUI>();
        endGameUI.Init();
        SetDurationText(endGameUI);
        SetScoreText(endGameUI);
        endGameUI.SetText("You Died!");
        StartCoroutine(endGameUI.Open());
        SoundManager.Instance.PlayEndGameSound();
    }

    private void SetDurationText(EndGameUI endGameUI)
    {
        float gameDuration = _totalGameTime;
        bool isMaxTime = false;
        if (gameDuration >= BossStageGameTimeInSeconds)
        {
            gameDuration = BossStageGameTimeInSeconds;
            isMaxTime = true;
        }
        TimeSpan duration = TimeSpan.FromSeconds(gameDuration);
        TimeSpan personalDuration = TimeSpan.FromSeconds(_personalDuration);
        string durationText = isMaxTime ? "MAX" : $"Survived: {duration:mm\\:ss}";
        bool newPersonalScore = false;
        if (duration > personalDuration)
        {
            newPersonalScore = true;
            _personalDuration = gameDuration;
            PlayerPrefs.SetFloat(_personalDurationKey, _personalDuration);
        }
        endGameUI.SetDurationText(durationText, newPersonalScore);
    }

    private void SetScoreText(EndGameUI endGameUI)
    {
        bool newPersonalScore = false;
        if (Score > _personalScore)
        {
            newPersonalScore = true;
            _personalScore = Score;
            AchievementsManager.Instance.UpdateGoal(AchievementType.HighestScore, Score);
            PlayerPrefs.SetFloat(_personalScoreKey, _personalScore);
        }
        endGameUI.SetScoreText($"Score: {Score}", newPersonalScore);
    }

    public void OnPlayerWin()
    {
        IsPaused = true;
        EndGameUI endGameUI = BasicUIManager.Instance.GetUI<EndGameUI>();
        endGameUI.Init();
        SetDurationText(endGameUI);
        SetScoreText(endGameUI);
        endGameUI.SetText("You Won!");
        StartCoroutine(endGameUI.Open());
        SoundManager.Instance.PlayVictorySound();
    }

    public void TriggerOnEnemyTakeDamage(EnemyCharacterController enemyCharacterController)
    {
        OnEnemyTakeDamage?.Invoke(enemyCharacterController);
    }

    public void TriggerOnEnemyDied(EnemyCharacterController enemyCharacterController)
    {
        OnEnemyDied?.Invoke(enemyCharacterController);
    }

    public void AddGlitchScore(float value)
    {
        GlitchScore += value;
        if (!GlitchedBossStage && GlitchScore >= GlitchedBossScoreThreshold && !BossStage)
        {
            GlitchedBossStage = true;
        }
    }

    public void AddScore(int value)
    {
        Score += value;
    }

    public void PauseGame()
    {
        if (IsPaused || BasicUIManager.Instance.GetUI<EndGameUI>().IsOpened)
        {
            return;
        }
        IsPaused = true;

        StartCoroutine(BasicUIManager.Instance.GetUI<PauseUI>().Open());
    }
}
