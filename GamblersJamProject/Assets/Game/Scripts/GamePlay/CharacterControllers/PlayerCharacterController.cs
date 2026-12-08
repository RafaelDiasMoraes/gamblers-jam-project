using Game.Scripts.GamePlay;
using Game.Scripts.GamePlay.Projectile;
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
    private InputActionReference move;
    
    [SerializeField]
    private InputActionReference attack;

    [SerializeField] private InputActionReference testAction;
    
    [SerializeField]
    private Animator animator;
    
    [SerializeField] private ProjectileData projectileData;

    private void Start()
    {
        health.Initialize();
        health.OnDeath += OnDeath;
        health.OnHealthChange += OnHealthChange;
        
        attack.action.started += OnAttackButton;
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
            animator.SetTrigger(CastSpell);
            var enemies = FindObjectsByType<EnemyCharacterController>();
            foreach (var enemyCharacterController in enemies)
            {
                enemyCharacterController.GetComponent<CharacterHealth>().TakeDamage(10);
            }
        }
    }

    private void OnAttackButton(InputAction.CallbackContext _)
    {
        var projectile = Instantiate(Resources.Load<ProjectileController>("BaseProjectile"), transform.position,
            Quaternion.identity);
        var ray = camera.ScreenPointToRay(Mouse.current.position.value);
        if(Physics.Raycast(ray, out RaycastHit hit))
        {
            var targetPosition = hit.point - transform.position;
            projectile.InitializeProjectile(new Vector3(targetPosition.x, 0, targetPosition.z).normalized,
                projectileData);
        }
    }

    private void OnDestroy()
    {
        attack.action.started -= OnAttackButton;
    }
}
