using System;
using System.Collections;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.GamePlay.Damage;
using Game.Scripts.GamePlay.Stats;
using Game.Scripts.GamePlay.TaskManager;
using UnityEngine;

public class CharacterStats : MonoBehaviour
{
   public event Action OnDeath;
   
   public event Action<float, float> OnHealthChange;
   public event Action<float> OnAttackSpeedChange;
   public event Action<float> OnSpeedChange;
   public event Action<DamageResult> OnDamageTaken;
   
   [SerializeField]
   private float baseHealth = 100;
   [SerializeField]
   private float baseHealthRegen = 0;
   [SerializeField] 
   private float baseSpeed = 10f;
   [SerializeField]
   private float basePercentDamageModifier = 1f;
   [SerializeField]
   private float baseCritChance = 0.1f;
   [SerializeField] 
   private float baseCritDamage = 1.1f;
   [SerializeField] 
   private float baseAttackSpeed;

   private float _currentMaxHealthWithModifiers;
   public float DamageTaken { get; private set; }
   public float CurrentMaxHealthWithModifiers => _currentMaxHealthWithModifiers;
   public float CurrentHealth => Mathf.Max(_currentMaxHealthWithModifiers - DamageTaken, 0f);
   public float CurrentHealthRegen { get; private set; }
   public float CurrentMaxSpeed { get; private set; }
   public float CurrentPercentDamageModifier { get;  private set; }
   public float CurrentPercentCritChance { get; private set; }
   public float CurrentCritDamageMultiplier { get; private set; }
   public float CurrentAttackSpeed {get; private set; }

   public bool IsInvulnerable
   {
      get
      {
         return _invulnerabilityTime <= _invulnerabilityDuration;
      }
   }

   private float _invulnerabilityTime;
   
   private float _invulnerabilityDuration;
   
   private StatModifierManager _statModifierManager;
   private IDamageCalculator _damageCalculator;
   private CancellationTokenSource _cancellationTokenSource = new ();
   public StatModifierManager StatModifierManager => _statModifierManager;

   private float _speedClockModifier;
   private float _attackSpeedClockModifier;
   private bool _glitchedStats;

   public bool isDead;

   public void Initialize(bool glitchedStats, float invulnerabilityDuration = 0)
   {
      _glitchedStats = glitchedStats;
      _invulnerabilityDuration = invulnerabilityDuration;
      isDead = false;
      
      UpdateHealthChangeEvent();

      _cancellationTokenSource.Cancel();
      _cancellationTokenSource = new CancellationTokenSource();
      HealthRegenTask(_cancellationTokenSource.Token).Forget();
      CheckEffectToRemove(_cancellationTokenSource.Token).Forget();

      GameTaskManager.Instance.OnCPUClockUpdate += OnCpuClockUpdate;
      
      Reset();
   }

   private void Update()
   {
      _invulnerabilityTime += Time.deltaTime;
   }

   public void Reset()
   {
      _statModifierManager = new StatModifierManager();
      _statModifierManager.OnStatModified += HandleOnStatModified;
      _damageCalculator = new PseudoRandomDistDamageCalculator();
      if (_glitchedStats)
      {
         _statModifierManager.AddStat(StatsType.Health, 0.5f, ModifierType.BasePercent);
         _statModifierManager.AddStat(StatsType.Speed, 0.5f, ModifierType.BasePercent);
         _statModifierManager.AddStat(StatsType.AttackSpeed, 0.5f, ModifierType.BasePercent);
         _statModifierManager.AddStat(StatsType.PercentDamage, 1f, ModifierType.BasePercent);
      }
      
      _invulnerabilityTime = 0;
      
      isDead = false;
      DamageTaken = 0;
      _currentMaxHealthWithModifiers = baseHealth;
      CurrentHealthRegen = baseHealthRegen;
      CurrentMaxSpeed = baseSpeed;
      CurrentPercentDamageModifier = basePercentDamageModifier;
      CurrentPercentCritChance = baseCritChance;
      CurrentCritDamageMultiplier = baseCritDamage;
      CurrentAttackSpeed = baseAttackSpeed;
      OnCpuClockUpdate(GameTaskManager.Instance.CurrentCPUClockValue);
   }

   private void OnCpuClockUpdate(int value)
   {
      float speedModifier = value >= 5 ? (value - 5) / 8f : (value - 5) / 10f;
      _speedClockModifier = 1 + speedModifier;
      HandleOnStatModified(StatsType.Speed);
      HandleOnStatModified(StatsType.AttackSpeed);
   }

   private void OnDestroy()
   {
      GameTaskManager.Instance.OnCPUClockUpdate -= OnCpuClockUpdate;
      _cancellationTokenSource?.Cancel();
      _cancellationTokenSource = null;
   }
   
   private void HandleOnStatModified(StatsType statusType)
   {
      switch (statusType)
      {
         case StatsType.Health:
         {
            float oldLife = _currentMaxHealthWithModifiers;
            _currentMaxHealthWithModifiers = _statModifierManager.GetStatWithModifiers(StatsType.Health, baseHealth);
            if (_currentMaxHealthWithModifiers <= 0)
            {
               Debug.LogWarning("MaxHealth is 0 or below");
               isDead = true;
               OnDeath?.Invoke();
               break;
            }
            if (oldLife > _currentMaxHealthWithModifiers && DamageTaken > 0)
            {
               float maxLifeLost = oldLife - _currentMaxHealthWithModifiers;
               DamageTaken = Mathf.Max(DamageTaken - maxLifeLost, 0);
            }
            UpdateHealthChangeEvent();
            break;
         }
         case StatsType.HealthRegen:
         {
            CurrentHealthRegen = _statModifierManager.GetStatWithModifiers(StatsType.HealthRegen, baseHealthRegen);
            break;
         }
         case StatsType.Speed:
         {
            CurrentMaxSpeed = _statModifierManager.GetStatWithModifiers(StatsType.Speed, baseSpeed) * _speedClockModifier;
            OnSpeedChange?.Invoke(CurrentMaxSpeed);
            break;
         }
         case StatsType.PercentDamage:
         {
            CurrentPercentDamageModifier = _statModifierManager.GetStatWithModifiers(StatsType.PercentDamage, basePercentDamageModifier);
            break;
         }
         case StatsType.CriticalChance:
         {
            CurrentPercentCritChance = _statModifierManager.GetStatWithModifiers(StatsType.CriticalChance, baseCritChance);
            break;
         }
         case StatsType.CriticalDamage:
         {
            CurrentCritDamageMultiplier = _statModifierManager.GetStatWithModifiers(StatsType.CriticalDamage, baseCritDamage);
            break;
         }
         case StatsType.AttackSpeed:
         {
            CurrentAttackSpeed = _statModifierManager.GetStatWithModifiers(StatsType.AttackSpeed, baseAttackSpeed) * _speedClockModifier;
            OnAttackSpeedChange?.Invoke(CurrentAttackSpeed);
            break;
         }
         
      }
   }
   
   public DamageResult CalculateDamage(float weaponDamage)
   {
      return _damageCalculator.Calculate(weaponDamage, CurrentPercentDamageModifier, CurrentPercentCritChance,
         CurrentCritDamageMultiplier);
   }

   public void TakeDamage(DamageResult damageResult)
   {
      if (isDead || IsInvulnerable)
      {
         return;
      }

      _invulnerabilityTime = 0;
      
      DamageTaken += damageResult.TotalDamage;
      OnDamageTaken?.Invoke(damageResult);
      
      if (CurrentHealth <= 0)
      {
         OnDeath?.Invoke();
         isDead = true;
      }
      
      UpdateHealthChangeEvent();
   }

   public void OnHeal(float heal)
   {
      if (isDead || DamageTaken == 0)
      {
         return;
      }
      
      DamageTaken = Mathf.Max(DamageTaken - heal, 0);
      UpdateHealthChangeEvent();
   }

   private void UpdateHealthChangeEvent()
   {
      OnHealthChange?.Invoke(CurrentHealth, _currentMaxHealthWithModifiers);
   }

   private async UniTask HealthRegenTask(CancellationToken token)
   {
      while (!token.IsCancellationRequested)
      {
         await UniTask.Yield(token);
         if (CurrentHealthRegen <= 0 || GameplayManager.Instance.IsPaused)
         {
            continue;
         }
         float healthRegen = CurrentHealthRegen;
         int cpuClockValue = GameTaskManager.Instance.CurrentCPUClockValue;
         if (cpuClockValue > 5)
         {
            healthRegen *= GameTaskManager.Instance.CurrentCpuSpeedCoefficient;
         }
         OnHeal(healthRegen * Time.deltaTime);
      }
   }

   private async UniTask CheckEffectToRemove(CancellationToken token)
   {
      while (!token.IsCancellationRequested)
      {
         _statModifierManager?.RemoveTimeEndedEffects();
         await UniTask.DelayFrame(30, cancellationToken: token);
      }
   }


}
