using System;
using Game.Scripts.GamePlay;
using Game.Scripts.GamePlay.Projectile;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerCharacterController : MonoBehaviour
{
    private static readonly int Run = Animator.StringToHash("Run");

    [SerializeField] private Camera camera;

    [SerializeField]
    private BasicCharacterController characterController;
    
    [SerializeField] 
    private InputActionReference move;
    
    [SerializeField]
    private InputActionReference attack;
    
    [SerializeField]
    private Animator animator;
    
    [SerializeField] private ProjectileData projectileData;

    private void Start()
    {
        attack.action.started += OnAttackButton;
    }

    // Update is called once per frame
    void Update()
    {
        var direction = move.action.ReadValue<Vector2>();
        
        characterController.UpdateMovement(new Vector3(direction.x, 0, direction.y));
        characterController.UpdateRotation();
        
        animator.SetBool(Run, direction.magnitude > 0);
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

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.transform.parent.CompareTag("PlayerProjectile"))
        {
            Debug.Log(other.name);
            other.gameObject.SetActive(false);
        }
    }
}
