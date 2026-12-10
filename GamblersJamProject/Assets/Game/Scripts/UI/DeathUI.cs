using UnityEngine;

public class DeathUI : MonoBaseUI
{
    public void RestartGame()
    {
        StartCoroutine(Close());
        GameplayManager.Instance.ResetGame();
    }
}
