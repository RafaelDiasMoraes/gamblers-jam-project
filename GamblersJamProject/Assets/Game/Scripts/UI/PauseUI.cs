using System.Collections;
using UnityEngine;

public class PauseUI : MonoBaseUI
{
    public void ClosePauseUI()
    {
        StartCoroutine(Close());
    }
    
    public void RestartGame()
    {
        StartCoroutine(Close());
        GameplayManager.Instance.ResetGame();
    }

    public override IEnumerator Close()
    {
        yield return base.Close();
        
        GameplayManager.Instance.IsPaused = false;
        
        yield return null;
    }
}
