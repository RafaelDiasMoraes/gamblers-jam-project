using System;
using Cysharp.Threading.Tasks;
using Game.Scripts.Core;
using Game.Scripts.GamePlay;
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

public class PlayerCharacterController : MonoBehaviour
{
    private static readonly int Run = Animator.StringToHash("Run");
    private static readonly int CastSpell = Animator.StringToHash("CastSpell");
    private static readonly int CastAnimationSpeed = Animator.StringToHash("CastSpellAnimationSpeed");

    [SerializeField] private CustomPlayerInputManager _playerInputManager;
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
    
    [SerializeField] private PassiveItemData startingPassiveItem;
    
    private PlayerInputActions _playerInputActions;
    public CharacterStats CharacterStats => stats;
    public PlayerInventory Inventory => inventory;

    private void Start()
    {
        _playerInputActions = _playerInputManager.PlayerInputActions;
        stats.Initialize();
        characterController.SetMaxSpeed(stats.CurrentMaxSpeed);
        float currentHealth = stats.CurrentHealth;
        OnHealthChange(currentHealth, currentHealth);
        OnAttackSpeedChange(stats.CurrentAttackSpeed);
        stats.OnDeath += OnDeath;
        stats.OnHealthChange += OnHealthChange;
        stats.OnAttackSpeedChange += OnAttackSpeedChange;
        stats.OnSpeedChange += OnSpeedChange;
        animatorEvents.OnAttack += OnAttack;
        inventory.Initialize(this);
        inventory.AddWeapon(startingWeapon);
        inventory.AddPassiveItem(startingPassiveItem);
        animator.SetBool(CastSpell, true);
        //test events
        _playerInputActions.Test.TestIncreaseMaxHealth.performed += TestIncreaseMaxHealth;
        _playerInputActions.Test.TestDecreaseMaxHealth.performed += TestDecreaseMaxHealth;
        _playerInputActions.Test.TestDrop.performed += HandleTestDrop;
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

        if (_playerInputActions != null)
        {
            _playerInputActions.Test.TestIncreaseMaxHealth.performed -= TestIncreaseMaxHealth;
            _playerInputActions.Test.TestDecreaseMaxHealth.performed -= TestDecreaseMaxHealth;
            _playerInputActions.Test.TestDrop.performed -= HandleTestDrop;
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
        Debug.Log("Player Death");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Chest"))
        {
            characterController.UpdateMovement(Vector3.zero);
            ItemDropManager.Instance.RequestDrop();
            Destroy(other.gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        var direction = _playerInputManager.PlayerInputActions.Player.Move.ReadValue<Vector2>();
        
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
            var hitDirection = (hitPoint - projectileSpawnPoint.position).normalized;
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
                await ProjectileUtility.AttackWithProjectile(false, projectileSpawnPoint.position, hitPoint,
                    weaponCurrentLevelData, destroyCancellationToken);
                
                await UniTask.Delay(ProjectileUtility.MultipleProjectileFireIntervalMs,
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
    
    private void HandleTestDrop(InputAction.CallbackContext callbackContext)
    {
        ItemDropManager.Instance.RequestDrop();
    }
    
}
