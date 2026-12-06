using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class WindowsBootingUI : MonoBaseUI
{
    protected override void Start()
    {
        BasicUIManager.Instance.RegisterUI(this);
        Enable();
    }
}
