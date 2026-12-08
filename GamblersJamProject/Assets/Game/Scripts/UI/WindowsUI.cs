using System;
using System.Collections;
using Game.Scripts.GamePlay.TaskManager;
using Game.Scripts.UI;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Random = System.Random;

public class WindowsUI : MonoBaseUI
{
    [FormerlySerializedAs("gameplayUI")] [SerializeField] GameWindowUI gameWindowUI;
    [SerializeField] GameTaskManagerUI gameTaskManagerUI;
    public override IEnumerator Open()
    {
        yield return base.Open();
        
        yield return gameWindowUI.Open();
        yield return gameTaskManagerUI.Open();
    }
}
