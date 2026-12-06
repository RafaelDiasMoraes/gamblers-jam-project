using UnityEngine;
using UnityEngine.InputSystem;

public class BasicCharacterController : MonoBehaviour
{
    [SerializeField]
    private CharacterController characterController;

    [SerializeField] private InputActionReference move;

    [SerializeField] private float maxSpeed = 10;
    
    [SerializeField] private float acceleration = 2;

    private Vector3 _speed;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var direction = move.action.ReadValue<Vector2>();
        
       UpdateMovement(direction);
    }

    void UpdateMovement(Vector2 direction)
    {
        if (direction.x != 0)
        {
            _speed.x += direction.x * acceleration * Time.deltaTime;
        }
        else if(Mathf.Abs(_speed.x) > 0.3f)
        {
            Debug.Log(-1 * _speed.x/Mathf.Abs(_speed.x));
            _speed.x += -1 * _speed.x/Mathf.Abs(_speed.x) *  acceleration * Time.deltaTime;
        }
        else
        {
            _speed.x = 0;
        }
        if (direction.y != 0)
        {
            _speed.z += direction.y * acceleration * Time.deltaTime;
        }
        else  if(Mathf.Abs(_speed.z) > 0.3f)
        {
            _speed.z += -1 * _speed.z/Mathf.Abs(_speed.z) *  acceleration * Time.deltaTime;
        }
        else
        {
            _speed.z = 0;
        }
        
        _speed = Vector3.ClampMagnitude(_speed, maxSpeed);

        
        characterController.Move(_speed * Time.deltaTime);
    }
}
