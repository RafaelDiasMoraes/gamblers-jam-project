using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerCharacterController : MonoBehaviour
{
    private static readonly int Run = Animator.StringToHash("Run");

    [SerializeField]
    private BasicCharacterController characterController;
    
    [SerializeField] 
    private InputActionReference move;
    
    [SerializeField]
    private Animator animator;

    // Update is called once per frame
    void Update()
    {
        var direction = move.action.ReadValue<Vector2>();
        
        characterController.UpdateMovement(new Vector3(direction.x, 0, direction.y));
        characterController.UpdateRotation();
        
        animator.SetBool(Run, direction.magnitude > 0);
    }
}
