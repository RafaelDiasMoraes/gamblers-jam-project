using UnityEngine;

public class BasicCharacterController : MonoBehaviour
{
    [SerializeField] private float acceleration = 2;

    [SerializeField] private CharacterController characterController;
    
    private Vector3 _speed;
    private float _maxSpeed;

    public void SetMaxSpeed(float maxSpeed)
    {
        _maxSpeed = maxSpeed;
    }

    public void UpdateMovement(Vector3 direction)
    {
        direction.Normalize();
        
        if (direction.x != 0)
        {
            _speed.x += direction.x * acceleration * Time.deltaTime;
        }
        else if(Mathf.Abs(_speed.x) > 0.3f)
        {
            _speed.x += -1 * _speed.x/Mathf.Abs(_speed.x) *  acceleration * Time.deltaTime;
        }
        else
        {
            _speed.x = 0;
        }
        if (direction.z != 0)
        {
            _speed.z += direction.z * acceleration * Time.deltaTime;
        }
        else  if(Mathf.Abs(_speed.z) > 0.3f)
        {
            _speed.z += -1 * _speed.z/Mathf.Abs(_speed.z) *  acceleration * Time.deltaTime;
        }
        else
        {
            _speed.z = 0;
        }
        
        _speed = Vector3.ClampMagnitude(_speed, _maxSpeed);
        
       characterController.SimpleMove(_speed);
    }

    public void UpdateRotation()
    {
        if (_speed.magnitude > 0.5f)
        {
            transform.rotation = Quaternion.LookRotation(_speed);
        }
    }
}
