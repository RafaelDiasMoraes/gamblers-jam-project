using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Core;
using Game.Scripts.GamePlay.CharacterControllers;
using Game.Scripts.GamePlay.Drop;
using Game.Scripts.GamePlay.Inventory;
using Game.Scripts.GamePlay.Projectile;
using Game.Scripts.GamePlay.Items.PassiveItems;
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
    private InputActionReference move;
    
    [SerializeField]
    private InputActionReference attack;
    
    [SerializeField]
    private InputActionReference escape;
    
    [SerializeField]
    private AnimatorEvents animatorEvents;
    
    [SerializeField]
    private Animator animator;
    
    [SerializeField] private Transform projectileSpawnPoint;

    [SerializeField] private WeaponData startingWeapon;
    
    [SerializeField] private PassiveItemData startingPassiveItem;
    
    private CancellationTokenSource  _projectileCancelationToken = new CancellationTokenSource();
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
        animatorEvents.OnAttack += OnAttack;
        
      
        //test events
        CustomPlayerInputManager.Instance.PlayerInputActions.Test.TestIncreaseMaxHealth.performed += TestIncreaseMaxHealth;
        CustomPlayerInputManager.Instance.PlayerInputActions.Test.TestDecreaseMaxHealth.performed += TestDecreaseMaxHealth;
        CustomPlayerInputManager.Instance.PlayerInputActions.Test.TestDrop.performed += HandleTestDrop;
        
        ResetComponent();
        animator.SetBool(CastSpell, false);
    }

    public void ResetComponent()
    {
        _projectileCancelationToken?.Cancel();
        
        _projectileCancelationToken = new CancellationTokenSource();
        stats.Initialize(false);
        characterController.SetMaxSpeed(stats.CurrentMaxSpeed);
        
        inventory.Initialize(this);
        inventory.AddWeapon(startingWeapon);
        inventory.AddPassiveItem(startingPassiveItem);
        
        float currentHealth = stats.CurrentHealth;
        OnHealthChange(currentHealth, currentHealth);
        OnAttackSpeedChange(stats.CurrentAttackSpeed);
        animator.SetBool(CastSpell, true);
        stats.Reset();
        
        transform.position = position;
        transform.rotation = rotation;
        
        gameplayHUD.ToggleBossHud(false);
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
            CustomPlayerInputManager.Instance.PlayerInputActions.Test.TestIncreaseMaxHealth.performed -= TestIncreaseMaxHealth;
            CustomPlayerInputManager.Instance.PlayerInputActions.Test.TestDecreaseMaxHealth.performed -= TestDecreaseMaxHealth;
            CustomPlayerInputManager.Instance.PlayerInputActions.Test.TestDrop.performed -= HandleTestDrop;
        }
        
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

    private void OnDeath()
    {
        GameplayManager.Instance.OnPlayerDeath();
        Debug.Log("Player Death");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Chest") || other.CompareTag("ChestGlitched"))
        {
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
                foreach (var weapon in inventory.Weapons)
                {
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
    
}
