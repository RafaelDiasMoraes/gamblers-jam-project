using Cysharp.Threading.Tasks;
using Game.Scripts.Core;
using Game.Scripts.GamePlay;
using Game.Scripts.GamePlay.Inventory;
using Game.Scripts.GamePlay.Projectile;
using Game.Scripts.GamePlay.Weapons;
using Game.Scripts.GamePlay.Stats;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCharacterController : MonoBehaviour
{
    private static readonly int Run = Animator.StringToHash("Run");
    private static readonly int CastSpell = Animator.StringToHash("CastSpell");
    private static readonly int CastAnimationSpeed = Animator.StringToHash("CastSpellAnimationSpeed");

    private const int MultipleProjectileFireIntervalMs = 150;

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
    private AnimatorEvents animatorEvents;
    
    [SerializeField]
    private Animator animator;
    
    [SerializeField] private Transform projectileSpawnPoint;

    [SerializeField] private WeaponData startingWeapon;
    [SerializeField] private int testWeaponLevel;
    
    private PlayerInputActions _playerInputActions;
    public CharacterStats CharacterStats => stats;

    private void Start()
    {
        _playerInputActions = new PlayerInputActions();
        _playerInputActions.Enable();
        stats.Initialize();
        characterController.SetMaxSpeed(stats.CurrentMaxSpeed);
        float currentHealth = stats.CurrentHealth;
        OnHealthChange(currentHealth, currentHealth);
        OnAttackSpeedChange(stats.CurrentAttackSpeed);
        stats.OnDeath += OnDeath;
        stats.OnHealthChange += OnHealthChange;
        stats.OnAttackSpeedChange += OnAttackSpeedChange;
        animatorEvents.OnAttack += OnAttack;
        inventory.AddWeapon(startingWeapon);
        animator.SetBool(CastSpell, true);
        //test events
        _playerInputActions.Test.TestIncreaseMaxHealth.performed += TestIncreaseMaxHealth;
        _playerInputActions.Test.TestDecreaseMaxHealth.performed += TestDecreaseMaxHealth;
    }
    
    private void OnDestroy()
    {
        if (stats != null)
        {
            stats.OnDeath -= OnDeath;
            stats.OnHealthChange -= OnHealthChange;
            stats.OnAttackSpeedChange -= OnAttackSpeedChange;
            stats = null;
        }
        _playerInputActions.Disable();
        
    }
    
    private void OnHealthChange(float current, float maxHealth)
    {
        gameplayHUD.UpdateHealthSlider(current, maxHealth);
    }

    private void OnAttackSpeedChange(float current)
    {
        animator.SetFloat(CastAnimationSpeed, current);
    }

    private void OnDeath()
    {
        Debug.Log("Player Death");
    }

    // Update is called once per frame
    void Update()
    {
        var direction = _playerInputActions.Player.Move.ReadValue<Vector2>();
        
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
                var weaponProjectileData = weaponCurrentLevelData.projectileData;
                
                switch (weaponCurrentLevelData.spreadType)
                {
                    case SpreadType.SideBySide:
                    {
                        var projectileSpreadData = ProjectileUtility.CalculateProjectileSpread(weaponCurrentLevelData.spreadType,
                            weaponCurrentLevelData.baseMultishot, projectileSpawnPoint.position, hitPoint);
                        foreach (var (originPoint, targetPoint) in projectileSpreadData)
                        {
                            var projectile = Instantiate(weaponProjectileData.projectilePrefab, originPoint,
                                Quaternion.identity);
                            projectile.InitializeProjectile(targetPoint, weaponProjectileData);
                        }
                        break;
                    }
                    // TODO: implement multishot types
                    default:
                    {
                        for (int i = 0; i < weaponCurrentLevelData.baseMultishot; i++)
                        {
                            var projectile = Instantiate(weaponProjectileData.projectilePrefab,
                                projectileSpawnPoint.position,
                                Quaternion.identity);
                            projectile.InitializeProjectile(hitPoint, weaponProjectileData);
                            await UniTask.Delay(MultipleProjectileFireIntervalMs,
                                cancellationToken: destroyCancellationToken);
                        }
                        break;
                    }
                }
                
                await UniTask.Delay(MultipleProjectileFireIntervalMs,
                    cancellationToken: destroyCancellationToken);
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
    
}
