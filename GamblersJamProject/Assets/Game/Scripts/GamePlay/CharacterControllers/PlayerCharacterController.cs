using Game.Scripts.GamePlay;
using Game.Scripts.GamePlay.Inventory;
using Game.Scripts.GamePlay.Weapons;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCharacterController : MonoBehaviour
{
    private static readonly int Run = Animator.StringToHash("Run");
    private static readonly int CastSpell = Animator.StringToHash("CastSpell");

    [SerializeField] private Camera camera;
    
    [SerializeField]
    private BasicCharacterController characterController;

    [SerializeField]
    private CharacterHealth health;
    
    [SerializeField]
    private PlayerInventory inventory;
    
    [SerializeField] 
    private InputActionReference move;
    
    [SerializeField]
    private InputActionReference attack;
    
    [SerializeField]
    private AnimatorEvents animatorEvents;

    [SerializeField] private InputActionReference testAction;
    
    [SerializeField]
    private Animator animator;
    
    [SerializeField] private Transform projectileSpawnPoint;

    [SerializeField] private WeaponData startingWeapon;
    [SerializeField] private int testWeaponLevel;
    
    // TODO: Make part of stats @rafa
    [SerializeField] private float attackCooldown;
    private float _timeForNextAttack;

    private void Start()
    {
        health.Initialize();
        health.OnDeath += OnDeath;
        health.OnHealthChange += OnHealthChange;
        animatorEvents.OnAttack += OnAttack;
        inventory.AddWeapon(startingWeapon);
    }

    private void OnHealthChange(int health)
    {
        if(!BasicUIManager.Instance)
            return;
        BasicUIManager.Instance.GetUI<GameplayHUD>().UpdateHealthSlider(health);
    }

    private void OnDeath()
    {
        Debug.Log("Player Death");
    }

    // Update is called once per frame
    void Update()
    {
        var direction = move.action.ReadValue<Vector2>();
        
        characterController.UpdateMovement(new Vector3(direction.x, 0, direction.y));
        characterController.UpdateRotation();
        
        animator.SetBool(Run, direction.magnitude > 0);

        if (testAction.action.triggered)
        {
 
           
        }

        _timeForNextAttack -= Time.deltaTime;
        if (_timeForNextAttack <= 0)
        {
            OnAttackTriggered();
            _timeForNextAttack = attackCooldown;
        }
    }
    private void OnAttack()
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
                for (int i = 0; i < weaponData.baseMultishot; i++)
                {
                    switch (weaponData.spreadType)
                    {
                        // TODO: implement multishot types
                        default:
                        {
                            var projectile = Instantiate(weaponProjectileData.projectilePrefab,
                                projectileSpawnPoint.position,
                                Quaternion.identity);
                            projectile.InitializeProjectile(hitPoint, weaponProjectileData);
                            break;
                        }
                    }
                }
            }
        }
    }

    private void OnAttackTriggered()
    {
        animator.SetTrigger(CastSpell);
    }
}
