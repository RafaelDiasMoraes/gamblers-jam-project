using System;
using UnityEngine;

public class AnimatorEvents : MonoBehaviour
{
    public Action OnAttack;
    
    void Attack()
    {
        OnAttack?.Invoke();   
    }
}
