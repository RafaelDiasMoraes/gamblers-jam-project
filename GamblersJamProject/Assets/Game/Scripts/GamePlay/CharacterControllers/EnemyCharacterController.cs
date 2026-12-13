using System;
using System.Collections;
using Cysharp.Threading.Tasks;
using Game.Scripts.GamePlay.Damage;
using Game.Scripts.GamePlay.Drop;
using Game.Scripts.GamePlay.Managers;
using Game.Scripts.GamePlay.Projectile;
using Game.Scripts.GamePlay.TaskManager;
using Game.Scripts.GamePlay.Weapons;
using Game.Scripts.UI;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class EnemyCharacterController : MonoBehaviour, IResetComponent
{
    private const int EnemyAttackMaxSimultaneousCollision = 5;
    private int _cullableLayerMask;
    private static readonly int Attack = Animator.StringToHash("Attack");
    private static readonly int Death = Animator.StringToHash("Death");
    private static readonly int AttackSpeed = Animator.StringToHash("AttackSpeed");
    
    private readonly Collider[] _hitColliders = new Collider[EnemyAttackMaxSimultaneousCollision];

    [SerializeField]
    private BasicCharacterController characterController;
    
    [SerializeField]
    private NavMeshAgent navMeshAgent;

    [SerializeField] private Collider collider;
    
    [SerializeField]
    private Animator animator;
    
    [SerializeField]
    private PlayerCharacterController player;
    
    [SerializeField]
    private CharacterStats stats;

    [SerializeField]
    private AnimatorEvents animatorEvents;

    [SerializeField] private SkinnedMeshRenderer meshRenderer;

    [SerializeField] public bool isBossEnemy;
    [SerializeField] public bool isGlitchedBossEnemy;
    
    [SerializeField] 
    private int Damage = 5;

    [SerializeField] 
    private int EnemyScore = 2;

    [SerializeField] private WeaponData weaponData;
    [SerializeField] private Transform attackOriginPoint;
    
    [SerializeField]
    private float distanceToAttack = 2;

    [SerializeField] private float ChestDropChance = 0.01f;
    [SerializeField] private GameObject chestDropPrefab;
    [SerializeField] private GameObject glitchedChestDropPrefab;
    
    [SerializeField]
    private float DeathAnimationTime = 2;

    [SerializeField] private Material glitchedMaterial;
    [SerializeField] private WeaponData glitchedWeaponData;

    [SerializeField]
    private bool stopToAttack;

    private bool IsApplyingForce
    {
        get
        {
            return applyForceTime < 0.5f;
        }
    }
    
    public CharacterStats Stats => stats;
    
    private GameplayHUD _gameplayHUD;
    private EnemyWaveState _enemyWaveState;
    private DamageNumbersUI _damageNumbersUI;
    private Material _originalMaterial;
    private bool _isGlitched;
    private RaycastHit[] _moveHits = new RaycastHit[5];

    private float applyForceTime;
    private Vector3 applyForceVector = Vector3.zero;
    public event Action<EnemyCharacterController> OnDie;

    public void Initialize(EnemyWaveState enemyWaveState, PlayerCharacterController player, DamageNumbersUI damageNumbersUI)
    {
        _originalMaterial = meshRenderer.material;
        this._enemyWaveState = enemyWaveState;
        this.player = player;
        _damageNumbersUI = damageNumbersUI;
        stats.OnDamageTaken += OnDamageTaken;
        stats.OnDeath += OnDeath;
        stats.OnAttackSpeedChange += OnAttackSpeedChange;
        stats.OnSpeedChange += OnSpeedChange;
        stats.OnHealthChange += OnHealthChange;
        animatorEvents.OnAttack += OnAttack;
    }

    private void OnDestroy()
    {
        stats.OnDamageTaken -= OnDamageTaken;
        stats.OnDeath -= OnDeath;
        stats.OnAttackSpeedChange -= OnAttackSpeedChange;
        stats.OnSpeedChange -= OnSpeedChange;
        stats.OnHealthChange -= OnHealthChange;
        animatorEvents.OnAttack -= OnAttack;
    }

    private void Start()
    {
        _gameplayHUD = BasicUIManager.Instance.GetUI<GameplayHUD>();
        _cullableLayerMask = LayerMask.GetMask("Cullable");
        gameObject.SetActive(false);
    }
    public void ResetComponent()
    {
        applyForceTime = 100;
        if (gameObject.activeInHierarchy)
        {
            StopAllCoroutines();
            EnemiesManager.Instance.DisableEnemy(_enemyWaveState, this);
        }
    }
    public void Update()
    {
        if (GameplayManager.Instance.IsPaused)
        {
            animator.enabled = false;
            if (navMeshAgent)
            {
                navMeshAgent.isStopped = true;
            }
            return;
        }
        else
        {
            if (navMeshAgent)
            {
                navMeshAgent.isStopped = false;
            }

            animator.enabled = true;
        }
        
        if (stats.isDead)
        {
            if (navMeshAgent)
            {
                navMeshAgent.isStopped = true;
            }
            return;
        }

        if (ApplyForceUpdate())
        {
            return;
        }
        
        var currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
        
        UpdateEnemyRotation(player.transform.position);
        
        if (Vector3.Distance(transform.position, player.transform.position) > distanceToAttack)
        {
            animator.SetBool(Attack, false);

            if (!currentAnimatorStateInfo.IsName("Attacking") || !stopToAttack)
            {
                if (navMeshAgent)
                {
                    navMeshAgent.SetDestination(player.transform.position);
                    navMeshAgent.stoppingDistance = distanceToAttack; 
                
                }
                else
                {
                    UpdateEnemyMovement(player.transform.position);
                }
            }
        }
        else
        {
            animator.SetBool(Attack, true);
        }
    }

    private void OnDamageTaken(DamageResult damageResult)
    {
        GameplayManager.Instance.TriggerOnEnemyTakeDamage(this);
        
        _damageNumbersUI.SpawnDamageNumber(transform.position, damageResult);
    }
    
    private void OnDeath()
    {
        collider.enabled = false;
        GameplayManager.Instance.AddScore(_isGlitched ? EnemyScore * 2 : EnemyScore);
        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        animator.SetTrigger(Death);
    
        float nextTime = Time.time + DeathAnimationTime;
        yield return new WaitUntil(() => Time.time > nextTime && !GameplayManager.Instance.IsPaused);
        
        GameplayManager.Instance.TriggerOnEnemyDied(this);
        EnemiesManager.Instance.DisableEnemy(_enemyWaveState, this);

        var dropManager = ItemDropManager.Instance;
        float earlyGameDropModifierHelp = dropManager.TotalDropCount < 6 ? 0.1f / (1 + dropManager.TotalDropCount) : 0;
        float itemDropModifier = 0.5f + (ItemDropManager.ItemDropModifierRate /
                                         (ItemDropManager.ItemDropModifierRate + dropManager.TotalDropCount));
        if (Random.value <= (ChestDropChance + earlyGameDropModifierHelp) * itemDropModifier)
        {
            dropManager.IncrementDropCount();
            float chestRandomRotation = Random.Range(-35, 35);
            var chestPrefab = _isGlitched ? glitchedChestDropPrefab : chestDropPrefab;
            var chest = Instantiate(chestPrefab, new Vector3(transform.position.x, 0, transform.position.z),
                Quaternion.AngleAxis(chestRandomRotation, Vector3.up));
            ItemDropManager.Instance.RegisterChestGameObject(chest);
   			IndicatorUI.Instance.AddIndicator(IndicatorType.Chest, chest.transform);
        }
        OnDie?.Invoke(this);
    }

    public void ApplyForce(Vector3 force)
    {
        if (IsApplyingForce)
        {
            return;
        }
        applyForceVector = force;
        applyForceTime = 0;
  
    }

    public bool ApplyForceUpdate()
    {
        if (stats.isDead || GameplayManager.Instance.IsPaused)
        {
            return false;
        }
        
        if (applyForceTime < 0.5f)
        {
            characterController.UpdateMovementInstant(applyForceVector * Time.deltaTime);
       
            applyForceTime += Time.deltaTime;
            
            return true;
        }
        
        return false;
    }
    public void UpdateEnemyMovement(Vector3 targetPosition)
    {
        var direction = targetPosition - transform.position;

        direction.y = 0;
        
        var validatedDirection = GetValidatedDirection(direction);
        
        characterController.UpdateMovement(validatedDirection);
        characterController.UpdateRotation();
    }

    public void UpdateEnemyRotation(Vector3 targetPosition)
    {
        var direction = targetPosition - transform.position;
        direction.y = 0;
        characterController.UpdateRotationDirectly(direction);
    }

    private Vector3 GetValidatedDirection(Vector3 direction)
    {
        Vector3 normalizedDirection = direction.normalized;
        int size = Physics.SphereCastNonAlloc(transform.position + normalizedDirection, 1f, normalizedDirection, _moveHits, 2, _cullableLayerMask);
        for (int i = 0; i < size; i++)
        {
            if (_moveHits[i].point != Vector3.zero && 
                _moveHits[i].collider.gameObject != gameObject)
            {
                return Vector3.Cross(direction, Vector3.up).normalized;
            }
        }

        return direction;
    }
    
    public void OnAttack()
    {
        if (weaponData)
        {
            var weapon = _isGlitched ? glitchedWeaponData.weaponLevels[0] : weaponData.weaponLevels[0];
            int projectileIntervalMs = 
                Mathf.FloorToInt(ProjectileUtility.MultipleProjectileFireTotalTime / stats.CurrentAttackSpeed);
            projectileIntervalMs = Mathf.Min(
                projectileIntervalMs /
                (weapon.spreadType is SpreadType.Linear or SpreadType.LinearWithSpread ? weapon.baseMultishot : 1),
                ProjectileUtility.DefaultMultipleProjectileFireIntervalMs
            );
            
            ProjectileUtility.AttackWithProjectile(true, attackOriginPoint, player.transform.position,
                weaponData, weapon, projectileIntervalMs, stats,destroyCancellationToken).Forget();
            return;
        }
        
        var size = Physics.OverlapSphereNonAlloc(attackOriginPoint.position, distanceToAttack, _hitColliders);
        for (int i = 0; i < size; i++)
        {
            if (_hitColliders[i].GetComponent<PlayerCharacterController>())
            {
                DamageResult damageResult = new() { TotalDamage = Damage, CritTier = 0 };
                if (stats)
                {
                    damageResult = stats.CalculateDamage(damageResult.TotalDamage);
                }
                
                _hitColliders[i].GetComponent<CharacterStats>().TakeDamage(damageResult);
            }
        }
    }
    
    private void OnAttackSpeedChange(float current)
    {
        animator.SetFloat(AttackSpeed, current);
    }

    private void OnSpeedChange(float current)
    {
        characterController.SetMaxSpeed(current);
        if (navMeshAgent)
        {
            navMeshAgent.speed = current;
        }
    }
    
    private void OnHealthChange(float current, float max)
    {
        if (isBossEnemy || isGlitchedBossEnemy)
        {
            _gameplayHUD.UpdateBossHealthSlider(current, max, isGlitchedBossEnemy);
        }
    }

    public void Spawn(Vector3 spawnPoint)
    {
        transform.position = spawnPoint;
        float maxGlitchScoreThreshold = GameplayManager.Instance.GlitchedBossScoreThreshold;
        float minGlitchScoreThreshold = (maxGlitchScoreThreshold + 1) / 10f;
        if (isBossEnemy || isGlitchedBossEnemy)
        {
            _isGlitched = false;
        }
        else
        {
            if(Random.Range(minGlitchScoreThreshold, maxGlitchScoreThreshold) < GameplayManager.Instance.GlitchScore)
            {
                _isGlitched = true;
                meshRenderer.material = glitchedMaterial;
            }
            else
            {
                _isGlitched = false;
                meshRenderer.material = _originalMaterial;
            }
        }
        
        stats.Initialize(_isGlitched);
        if (isBossEnemy || isGlitchedBossEnemy)
        {
            _gameplayHUD.ToggleBossHud(true);
            _gameplayHUD.UpdateBossHealthSlider(stats.CurrentHealth, stats.CurrentMaxHealthWithModifiers,
                isGlitchedBossEnemy);
            
            IndicatorUI.Instance.AddIndicator(IndicatorType.Boss, transform);
        }
        OnSpeedChange(GameTaskManager.Instance.CurrentCPUClockValue);
        OnAttackSpeedChange(stats.CurrentMaxSpeed);
        
        gameObject.SetActive(true);
        collider.enabled = true;
    }
}
