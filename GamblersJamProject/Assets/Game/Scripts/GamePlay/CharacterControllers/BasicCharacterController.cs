using Game.Scripts.GamePlay.TaskManager;
using UnityEngine;

public class BasicCharacterController : MonoBehaviour
{
    [SerializeField] private float acceleration = 2;

    [SerializeField] private CharacterController characterController;
    
    [SerializeField]
    private float[] _cpuSpeedCharacterSpeedModifier = new float[12]
    {
        1,1,1,1,1,1,1,1,1,1,1,1
    };
    
    private float frameRate = 3;

    private float frameIncrement = 0;
    
    private Vector3 _speed;
    private float _maxSpeed;
    
    private float _fakeUpdateDelayTime;
    private float _slowCpuSpeedUpdateModifier = 1f;
    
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
            // _fakeUpdateDelayTime -= Time.deltaTime;
            // if (_fakeUpdateDelayTime > 0)
            // {
            //     return;
            // }
            //
            // float coefficient = GameTaskManager.Instance.HalfCurrentCpuSpeedCoefficient;
            // _fakeUpdateDelayTime = coefficient / 60;
            // _cpuSpeedCharacterSpeedModifier = coefficient;
            // _speed = direction * (_maxSpeed * _cpuSpeedCharacterSpeedModifier);
            // characterController.SimpleMove(_speed);
            
            frameIncrement += Time.fixedDeltaTime;
            
            if (frameIncrement >= GameTaskManager.Instance.HalfCurrentCpuSpeedCoefficient / 60)
            {
                _speed.y = -9.98f * frameIncrement;
                
                characterController.Move(_speed * (frameIncrement * _cpuSpeedCharacterSpeedModifier[GameTaskManager.Instance.CurrentCPUClockValue]) );
                frameIncrement = 0;
            }
        
            return;
        }
        
    
        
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
