using System.Collections;
using Game.Scripts.GamePlay.TaskManager;
using UnityEngine;

public class BasicCharacterController : MonoBehaviour
{
    [SerializeField] private float acceleration = 2;

    [SerializeField] private CharacterController characterController;
    
    private float _frameIncrement = 0;
    
    private Vector3 _speed;
    private float _maxSpeed;
    
    public void SetMaxSpeed(float maxSpeed)
    {
        _maxSpeed = maxSpeed;
        acceleration = maxSpeed * 5f;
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
        
        if (GameTaskManager.Instance.CurrentCPUClockValue < 4)
        {
            _frameIncrement += Time.fixedDeltaTime;
            float frameTime = GameTaskManager.Instance.CurrentCpuSpeedFrameTime;
            if (_frameIncrement >= frameTime)
            {
                _speed.y = -9.98f * frameTime;
                
                characterController.Move(_speed * (frameTime / 2));
                _frameIncrement = 0;
            }
            return;
        }
        
        characterController.SimpleMove(_speed);

    }

    public void UpdateMovementInstant(Vector3 speed)
    {
        if(characterController)
            characterController.SimpleMove(speed);
    }

    public void UpdateRotation()
    {
        var horizontalSpeed = new Vector3(_speed.x, 0, _speed.z);
        if (horizontalSpeed.magnitude > 0.5f)
        {
            transform.rotation = Quaternion.LookRotation(horizontalSpeed);
        }
    }

    public void UpdateRotationDirectly(Vector3 direction)
    {
        transform.rotation = Quaternion.LookRotation(direction);
    }
}
