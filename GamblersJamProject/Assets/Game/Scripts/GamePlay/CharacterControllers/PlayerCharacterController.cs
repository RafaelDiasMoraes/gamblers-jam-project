using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Core;
using Game.Scripts.GamePlay;
using Game.Scripts.GamePlay.CharacterControllers;
using Game.Scripts.GamePlay.Damage;
using Game.Scripts.GamePlay.Drop;
using Game.Scripts.GamePlay.Drop.DescriptionGenerator;
using Game.Scripts.GamePlay.Inventory;
using Game.Scripts.GamePlay.Items;
using Game.Scripts.GamePlay.Projectile;
using Game.Scripts.GamePlay.Items.PassiveItems;
using Game.Scripts.GamePlay.Managers;
using Game.Scripts.GamePlay.Weapons;
using Game.Scripts.GamePlay.Stats;
using Game.Scripts.UI;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCharacterController : MonoBehaviour, IResetComponent
{
    private static readonly int Run = Animator.StringToHash("Run");
    private static readonly int CastSpell = Animator.StringToHash("CastSpell");
    private static readonly int CastAnimationSpeed = Animator.StringToHash("CastSpellAnimationSpeed");
    
    [SerializeField] private Camera camera;
    [SerializeField] private GameplayHUD gameplayHUD;
    [SerializeField]
    private BasicCharacterController characterController;

    [SerializeField]
    private CharacterStats stats;
    
    [SerializeField]
    private PlayerInventory inventory;
    
    [SerializeField]
    private AnimatorEvents animatorEvents;
    
    [SerializeField]
    private Animator animator;
    
    [SerializeField] private Transform projectileSpawnPoint;

    [SerializeField] private WeaponData[] startingWeapon;
    
    [SerializeField] private PassiveItemData[] startingPassiveItem;

    [SerializeField] private ParticleSystem hitParticle;
    
    [SerializeField] private float InvincibilityDuration = 0.5f;
    
    private CancellationTokenSource  _projectileCancelationToken = new CancellationTokenSource();
    private CancellationTokenSource _starterItemCancellationToken = new CancellationTokenSource();
    public CharacterStats CharacterStats => stats;
    public PlayerInventory Inventory => inventory;

    public Vector3 position;
    public Quaternion rotation;
    
    private void Start()
    {
        position = transform.position;
        rotation = transform.rotation;
        
        stats.OnDeath += OnDeath;
        stats.OnHealthChange += OnHealthChange;
        stats.OnAttackSpeedChange += OnAttackSpeedChange;
        stats.OnSpeedChange += OnSpeedChange;
        stats.OnDamageTaken += OnDamageTaken;
        animatorEvents.OnAttack += OnAttack;
        
#if UNITY_EDITOR
        //test events
        CustomPlayerInputManager.Instance.PlayerInputActions.Test.TestIncreaseMaxHealth.performed += TestIncreaseMaxHealth;
        CustomPlayerInputManager.Instance.PlayerInputActions.Test.TestDecreaseMaxHealth.performed += TestDecreaseMaxHealth;
        CustomPlayerInputManager.Instance.PlayerInputActions.Test.TestDrop.performed += HandleTestDrop;
        CustomPlayerInputManager.Instance.PlayerInputActions.Test.TestBoss.performed += HandleTestBoss;
        CustomPlayerInputManager.Instance.PlayerInputActions.Test.TestKillAll.performed += HandleTestKillAll;
#endif
        GameplayManager.Instance.GameStarted += HandleOnGameStart;
        ResetComponent();
        animator.SetBool(CastSpell, false);
    }

    public void ResetComponent()
    {
        _projectileCancelationToken?.Cancel();
        
        _projectileCancelationToken = new CancellationTokenSource();
        stats.Initialize(false, InvincibilityDuration);
        characterController.SetMaxSpeed(stats.CurrentMaxSpeed);
        
        inventory.Initialize(this);
        
        float currentHealth = stats.CurrentHealth;
        OnHealthChange(currentHealth, currentHealth);
        OnAttackSpeedChange(stats.CurrentAttackSpeed);
        animator.SetBool(CastSpell, true);
        stats.Reset();
        
        transform.position = position;
        transform.rotation = rotation;
        
        gameplayHUD.ToggleBossHud(false);
        StartCoroutine(gameplayHUD.Close());
    }

    private void HandleOnGameStart()
    {
        _starterItemCancellationToken?.Cancel();
        _starterItemCancellationToken = new CancellationTokenSource();
        CancellationTokenSource linkedTcs = 
            CancellationTokenSource.CreateLinkedTokenSource(_starterItemCancellationToken.Token, destroyCancellationToken);
        OnGameStart(linkedTcs.Token).Forget();
    }

    private async UniTask OnGameStart(CancellationToken token)
    {
        await ShowInitialItemsPicker(token);
        await gameplayHUD.Open();
    }
    
    private void OnDestroy()
    {
        if (stats != null)
        {
            stats.OnDeath -= OnDeath;
            stats.OnHealthChange -= OnHealthChange;
            stats.OnAttackSpeedChange -= OnAttackSpeedChange;
            stats.OnSpeedChange -= OnSpeedChange;
            stats = null;
        }

        if (CustomPlayerInputManager.Instance.PlayerInputActions != null)
        {
#if UNITY_EDITOR
            CustomPlayerInputManager.Instance.PlayerInputActions.Test.TestIncreaseMaxHealth.performed -= TestIncreaseMaxHealth;
            CustomPlayerInputManager.Instance.PlayerInputActions.Test.TestDecreaseMaxHealth.performed -= TestDecreaseMaxHealth;
            CustomPlayerInputManager.Instance.PlayerInputActions.Test.TestDrop.performed -= HandleTestDrop;
#endif
        }
        GameplayManager.Instance.GameStarted -= HandleOnGameStart;
        
    }
    
    private void OnHealthChange(float current, float maxHealth)
    {
        gameplayHUD.UpdateHealthSlider(current, maxHealth);
    }

    private void OnAttackSpeedChange(float current)
    {
        animator.SetFloat(CastAnimationSpeed, current);
    }
    
    private void OnSpeedChange(float current)
    {
        characterController.SetMaxSpeed(current);
    }
    
    private void OnDamageTaken(DamageResult _)
    {
        SoundManager.Instance.PlayPlayerDamageSound(characterController.transform);
        hitParticle.Play(true);
    }

    private void OnDeath()
    {
        GameplayManager.Instance.OnPlayerDeath();
        Debug.Log("Player Death");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Chest") || other.CompareTag("ChestGlitched"))
        {
            SoundManager.Instance.PlayPickupChestSound();
            characterController.UpdateMovement(Vector3.zero);
            ItemDropManager.Instance.RequestDrop(other.CompareTag("ChestGlitched"));
            Destroy(other.gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (CustomPlayerInputManager.Instance.PlayerInputActions.Player.Escape.IsPressed())
        {
            GameplayManager.Instance.PauseGame();
        }
        
        var direction = CustomPlayerInputManager.Instance.PlayerInputActions.Player.Move.ReadValue<Vector2>();
        SoundManager.Instance.PlayFootsteps(direction);
        
        if (GameplayManager.Instance.IsPaused)
        {
            animator.enabled = false;
            return;
        }
        else
        {
            animator.enabled = true;
        }
        characterController.UpdateMovement(new Vector3(direction.x, 0, direction.y));
        characterController.UpdateRotation();
        
        animator.SetBool(Run, direction.magnitude > 0);
    }

    private void OnAttack()
    {
        OnAttackAsync().Forget();
    }
    
    private async UniTaskVoid OnAttackAsync()
    {
        if(GameplayInputManager.Instance.MouseRaycastPosition(out var hitPoint, LayerMask.GetMask("GroundCollider")))
        {
            if (inventory?.Weapons.Count > 0)
            {
                int index = 0;
                foreach (var weapon in inventory.Weapons)
                {
                    if (index++ >= inventory.MaxItemCount)
                    {
                        continue;
                    }
                    if (weapon is not WeaponItem weaponItem)
                    {
                        continue;
                    }

                    if (weaponItem.CurrentCooldown > 0)
                    {
                        weaponItem.ReduceCooldown();
                        continue;
                    }
                    weaponItem.ResetCooldown();
                    
                    var weaponData = weaponItem.WeaponData;
                    var weaponCurrentLevelData = weaponData.weaponLevels[weaponItem.CurrentLevel];
                    
                    int defaultProjectileIntervalMs =
                        Mathf.FloorToInt(ProjectileUtility.DefaultMultipleProjectileFireIntervalMs / stats.CurrentAttackSpeed);
                    int projectileIntervalMs = 
                        Mathf.FloorToInt(ProjectileUtility.MultipleProjectileFireTotalTime / stats.CurrentAttackSpeed);
                    projectileIntervalMs = Mathf.Min(
                        projectileIntervalMs / ProjectileUtility.CalculateProjectileShotsCountForWeapons(Inventory.Weapons),
                        defaultProjectileIntervalMs
                    );
                    
                    await ProjectileUtility.AttackWithProjectile(false, projectileSpawnPoint, hitPoint, weaponData,
                        weaponCurrentLevelData, projectileIntervalMs, stats, _projectileCancelationToken.Token);
                    
                    await UniTask.Delay(projectileIntervalMs, cancellationToken: _projectileCancelationToken.Token);
                }
            }
        }
    }

    private async UniTask ShowInitialItemsPicker(CancellationToken token = default)
    {
        await GetStarterWeapon(token);
        await GetStarterItem(token);

    }

    private async UniTask GetStarterWeapon(CancellationToken token = default)
    {
        if (startingWeapon.Length <= 0)
        {
            return;
        }
        int weaponMax = Math.Min(3, startingWeapon.Length);
        List<WeaponData> pool = new (startingWeapon);
        List<DropItem> weaponItems = new (weaponMax);
        List<UniTask> weaponItemTask = new (weaponMax);
        for (int i = 0; i < weaponMax; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, pool.Count);
            WeaponData randomWeapon = pool[randomIndex];
            WeaponLevelData firstLevel = randomWeapon.weaponLevels[0];
            pool.RemoveAt(randomIndex);
            string description = WeaponDescriptionGeneratorUtils.GetWeaponLevelDataDescription(firstLevel, null);
            weaponItemTask.Add(ItemDataToDropItemTask(randomWeapon, description, weaponItems));
        }

        await UniTask.WhenAll(weaponItemTask);
        await ItemDropManager.Instance.ShowDropItemUI(weaponItems, token);
    }

    private async UniTask GetStarterItem(CancellationToken token = default)
    {
        if (startingPassiveItem.Length <= 0)
        {
            return;
        }
        int passiveItemMax = Math.Min(3, startingPassiveItem.Length);
        List<PassiveItemData> pool = new (startingPassiveItem);
        List<DropItem> passiveItems = new (passiveItemMax);
        List<UniTask> passiveItemTask = new (passiveItemMax);
        for (int i = 0; i < passiveItemMax; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, pool.Count);
            PassiveItemData randomItem = pool[randomIndex];
            PassiveItemEffectTriggerData firstLevel = randomItem.effectTriggersPerLevel[0];
            string description =
                ItemDescriptionGeneratorUtils.GetComparativePassiveItemEffectTriggerDataText(firstLevel, null);
            pool.RemoveAt(randomIndex);
            passiveItemTask.Add(ItemDataToDropItemTask(randomItem, description, passiveItems));
        }

        await UniTask.WhenAll(passiveItemTask);
        await ItemDropManager.Instance.ShowDropItemUI(passiveItems, token);
    }

    private async UniTask ItemDataToDropItemTask(BaseItemData baseItemData, string description, List<DropItem> sourceList)
    {
        Sprite iconSprite = await SpriteProvider.Instance.RequestSprite(baseItemData.itemPath);
        sourceList.Add(new DropItem(baseItemData.itemName, iconSprite, -1, description));
    }
    #if UNITY_EDITOR
    private void TestDecreaseMaxHealth(InputAction.CallbackContext callbackContext)
    {
        if (stats == null)
        {
            return;
        }

        stats.StatModifierManager.AddStat(StatsType.Health, -10, ModifierType.Flat);
    }

    private void TestIncreaseMaxHealth(InputAction.CallbackContext callbackContext)
    {
        if (stats == null)
        {
            return;
        }

        stats.StatModifierManager.AddStat(StatsType.Health, 10, ModifierType.Flat);
    }
    
    private void HandleTestDrop(InputAction.CallbackContext callbackContext)
    {
        ItemDropManager.Instance.RequestDrop();
        ItemDropManager.Instance.RequestDrop();
    }

    private void HandleTestBoss(InputAction.CallbackContext callbackContext)
    {
        GameplayManager.Instance.TotalGameTime += GameplayManager.Instance.TimeUntilBossStage;
    }
    
    private void HandleTestKillAll(InputAction.CallbackContext callbackContext)
    {
        var enemies = FindObjectsByType<EnemyCharacterController>();
        
        foreach (var enemyCharacterController in enemies)
        {
            var characterStats = enemyCharacterController.Stats;
            characterStats.TakeDamage(
                new DamageResult
                {
                    CritTier = 0,
                    TotalDamage = float.MaxValue
                }
            );
        }
    }
    
    #endif
    
}
