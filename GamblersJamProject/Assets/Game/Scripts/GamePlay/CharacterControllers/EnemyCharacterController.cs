using System;
using System.Collections;
using UnityEngine;

public class EnemyCharacterController : MonoBehaviour
{
    [SerializeField]
    private BasicCharacterController characterController;
    private static readonly int Attack = Animator.StringToHash("Attack");
    private static readonly int Death = Animator.StringToHash("Death");
    private static readonly int AttackSpeed = Animator.StringToHash("AttackSpeed");

    [SerializeField]
    private Animator animator;
    
    [SerializeField]
    private PlayerCharacterController player;
    
    [SerializeField]
    private CharacterStats stats;

    [SerializeField]
    private AnimatorEvents animatorEvents;
    
    [SerializeField] 
    private int Demage = 5;
    
    [SerializeField]
    private float distanceToAttack = 2;
    
    [SerializeField]
    private float DeathAnimationTime = 2;

    private EnemyTemplate enemyTemplate;

    public void Initialize(EnemyTemplate enemyTemplate, PlayerCharacterController player)
    {
        this.enemyTemplate = enemyTemplate;
        this.player = player;
        stats.OnDeath += OnDeath;
        stats.OnAttackSpeedChange += OnAttackSpeedChange;
        animatorEvents.OnAttack += OnAttack;
    }


    private void Start()
    {
        gameObject.SetActive(false);
    }

    public void Update()
    {
        if (stats.isDead)
        {
            return;
        }
        if (Vector3.Distance(transform.position, player.transform.position) > distanceToAttack)
        {
            animator.SetBool(Attack, false);
            UpdateEnemyMovement(player.transform.position);
        }
        else
        {
            animator.SetBool(Attack, true);
        }
    }
    
    private void OnDeath()
    {
        StartCoroutine(DeathRoutine());

    }

    private IEnumerator DeathRoutine()
    {
        animator.SetTrigger(Death);
        yield return new WaitForSeconds(DeathAnimationTime);
        EnemiesManager.Instance.DisableEnemy(enemyTemplate, this);
    }
    
    public void UpdateEnemyMovement(Vector3 targetPosition)
    {
        var direction = targetPosition - transform.position;

        direction.y = 0;
        
        var validatedDirection = GetValidatedDirection(direction);
        
        characterController.UpdateMovement(validatedDirection);
        characterController.UpdateRotation();
    }

    public Vector3 GetValidatedDirection(Vector3 direction)
    {
        RaycastHit[] hits = new RaycastHit[5];
        var size = Physics.RaycastNonAlloc(transform.position ,direction.normalized, hits, 2);
        for (int i = 0; i < size; i++)
        {
            if (hits[i].point != Vector3.zero && 
                hits[i].collider.gameObject != gameObject && 
                hits[i].collider.gameObject.layer != LayerMask.NameToLayer("Enemy") &&
                hits[i].collider.gameObject.layer != LayerMask.NameToLayer("Player") )
            {
                return Vector3.Cross(direction, Vector3.up).normalized;
            }
        }

        return direction;
    }

    public void OnAttack()
    {
        RaycastHit[] hits = new RaycastHit[5];
        var size = Physics.RaycastNonAlloc(transform.position, player.transform.position - transform.position, hits, 2.5f);
        for (int i = 0; i < size; i++)
        {
            if (hits[i].collider.GetComponent<PlayerCharacterController>())
            {
                hits[i].collider.GetComponent<CharacterStats>().TakeDamage(Demage);
            }
        }
    }
    
    private void OnAttackSpeedChange(float current)
    {
        animator.SetFloat(AttackSpeed, current);
    }

    public void Spawn( Vector3 spawnPoint)
    {
        transform.position = spawnPoint;
        
        stats.Initialize();
        characterController.SetMaxSpeed(stats.CurrentMaxSpeed);
        OnAttackSpeedChange(stats.CurrentMaxSpeed);
        gameObject.SetActive(true);
    }
}
