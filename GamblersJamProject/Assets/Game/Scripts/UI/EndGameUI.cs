using TMPro;
using UnityEngine;

public class EndGameUI : MonoBaseUI
{
    [SerializeField] TextMeshProUGUI endGameUIText;
    public void RestartGame()
    {
        StartCoroutine(Close());
        GameplayManager.Instance.ResetGame();
    }

    public void SetText(string text)
    {
        endGameUIText.text = text;
    }
}
