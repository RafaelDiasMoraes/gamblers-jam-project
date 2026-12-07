using System;
using UnityEngine;

public class EnemyCharacterController : MonoBehaviour
{
    [SerializeField]
    private BasicCharacterController characterController;
    private static readonly int Attack = Animator.StringToHash("Attack");

    [SerializeField]
    private Animator animator;
    
    [SerializeField]
    private PlayerCharacterController player;

    [SerializeField]
    private float distanceToAttack = 2;

    private EnemyTemplate enemyTemplate;
    public void Initialize(EnemyTemplate enemyTemplate, PlayerCharacterController player)
    {
        this.enemyTemplate = enemyTemplate;
        this.player = player;
    }

    private void Start()
    {
        gameObject.SetActive(false);
    }

    public void Update()
    {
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

    public void Disable()
    { 
        EnemiesManager.Instance.DisableEnemy(enemyTemplate, this);
    }


    public void Spawn( Vector3 spawnPoint)
    {
        transform.position = spawnPoint;
        gameObject.SetActive(true);
    }
}
