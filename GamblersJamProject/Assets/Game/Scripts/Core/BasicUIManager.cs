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
        if(_uisMap.TryGetValue(typeof(T), out IBaseUI ui))
            return ui as T;
        return null;
    }

    private void OnDestroy()
    {
        _uisMap.Clear();
    }
}
