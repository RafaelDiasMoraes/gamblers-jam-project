using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerCharacterController : MonoBehaviour
{
    [SerializeField]
    private BasicCharacterController characterController;
    
    [SerializeField] 
    private InputActionReference move;

    // Update is called once per frame
    void Update()
    {
        var direction = move.action.ReadValue<Vector2>();
        
        characterController.UpdateMovement(new Vector3(direction.x, 0, direction.y));
    }
}
