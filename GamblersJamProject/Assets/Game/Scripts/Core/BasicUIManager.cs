using System;
using System.Collections.Generic;
using UnityEngine;

public class BasicUIManager : MonoBehaviour
{
    public static BasicUIManager Instance;

    private Dictionary<Type, IBaseUI> _uisMap = new Dictionary<Type, IBaseUI>();
    
    public void Awake()
    {
        Instance = this;
    }

    public void RegisterUI(IBaseUI reference)
    {
        if (!_uisMap.ContainsKey(reference.GetType()))
        {
            _uisMap.Add(reference.GetType(), reference);
        }
    }

    public T GetUI<T>() where T : class, IBaseUI
    {
        return _uisMap[typeof(T)] as T;
    }
}
