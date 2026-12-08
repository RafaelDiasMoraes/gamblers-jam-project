using Game.Scripts.Core;
using Game.Scripts.GamePlay;
using Game.Scripts.GamePlay.Projectile;
using Game.Scripts.GamePlay.Stats;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCharacterController : MonoBehaviour
{
    private static readonly int Run = Animator.StringToHash("Run");
    private static readonly int CastSpell = Animator.StringToHash("CastSpell");
    private static readonly int CastAnimationSpeed = Animator.StringToHash("CastSpellAnimationSpeed");

    [SerializeField] private Camera camera;
    
    [SerializeField]
    private BasicCharacterController characterController;

    [SerializeField]
    private CharacterStats stats;
    
    [SerializeField]
    private AnimatorEvents animatorEvents;
    
    [SerializeField]
    private Animator animator;
    
    [SerializeField] private ProjectileData projectileData;
    
    [SerializeField] private Transform projectileSpawnPoint;
    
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
        _playerInputActions.Player.Attack.started += OnAttackButton;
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
        _playerInputActions.Player.Attack.started -= OnAttackButton;
        
    }
    
    private void OnHealthChange(float current, float maxHealth)
    {
        if(!BasicUIManager.Instance)
            return;
        BasicUIManager.Instance.GetUI<GameplayHUD>().UpdateHealthSlider(current, maxHealth);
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
        var projectile = Instantiate(Resources.Load<ProjectileController>("BaseProjectile"), projectileSpawnPoint.position,
            Quaternion.identity);
 
        if(GameplayInputManager.Instance.MouseRaycastPosition(out var hitPoint, LayerMask.GetMask("GroundCollider")))
        {
            projectile.InitializeProjectile(hitPoint, projectileData);
        }
    }

    private void OnAttackButton(InputAction.CallbackContext obj)
    {
        animator.SetTrigger(CastSpell);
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
