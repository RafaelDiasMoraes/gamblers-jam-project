using System;
using System.Collections;
using Game.Scripts.GamePlay.TaskManager;
using Game.Scripts.UI;
using UnityEngine;
using UnityEngine.UI;
using Random = System.Random;

public class WindowsUI : MonoBaseUI
{
    [SerializeField] GameplayUI gameplayUI;
    [SerializeField] GameTaskManagerUI gameTaskManagerUI;
    public override IEnumerator Open()
    {
        yield return base.Open();
        
        yield return gameplayUI.Open();
        yield return gameTaskManagerUI.Open();
    }
}
