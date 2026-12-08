using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerCharacterController : MonoBehaviour
{
    private static readonly int Run = Animator.StringToHash("Run");
    private static readonly int CastSpell = Animator.StringToHash("CastSpell");

    [SerializeField]
    private BasicCharacterController characterController;

    [SerializeField]
    private CharacterHealth health;
    
    [SerializeField] 
    private InputActionReference move;

    [SerializeField] private InputActionReference testAction;
    
    [SerializeField]
    private Animator animator;

    private void Start()
    {
        health.Initialize();
        health.OnDeath += OnDeath;
        health.OnHealthChange += OnHealthChange;
        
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
}
