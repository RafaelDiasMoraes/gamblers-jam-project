using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Game.Scripts.Core;
using TMPro;
using UnityEngine;

public class EndGameUI : MonoBaseUI
{
    [SerializeField] private TextMeshProUGUI durationText;
    [SerializeField] private GameObject personalDurationRecordIcon;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject personalScoreRecordIcon;
    [SerializeField] TextMeshProUGUI endGameUIText;
    [SerializeField] private Color personalRecordColor;
    private Color _defaultDurationColor, _defaultScoreColor;
    private CancellationTokenSource _personalRecordCts = new CancellationTokenSource();


    private void Awake()
    {
        _defaultDurationColor = durationText.color;
        _defaultScoreColor = scoreText.color;
    }

    public void RestartGame()
    {
        StartCoroutine(Close());
        GameplayManager.Instance.ResetGame();
    }

    public void Init()
    {
        endGameUIText.text = string.Empty;
        durationText.text = string.Empty;
        durationText.color = _defaultDurationColor;
        scoreText.text = string.Empty;
        scoreText.color = _defaultScoreColor;
        personalDurationRecordIcon.SetActive(false);
        personalScoreRecordIcon.SetActive(false);
        _personalRecordCts?.Cancel();
        _personalRecordCts = new CancellationTokenSource();
        SoundManager.Instance.PlayEndGameSound();
    }

    public void SetText(string text)
    {
        endGameUIText.text = text;
    }

    public void SetScoreText(string text, bool isRecord)
    {
        scoreText.text = text;
        if (isRecord)
        {
            PlayPersonalRecordAnimation(scoreText, personalScoreRecordIcon, _personalRecordCts.Token).Forget();
        }
    }
    
    public void SetDurationText(string text, bool isRecord)
    {
        durationText.text = text;
        if (isRecord)
        {
            PlayPersonalRecordAnimation(durationText, personalDurationRecordIcon, _personalRecordCts.Token).Forget();
        }
    }
    
    private async UniTask PlayPersonalRecordAnimation(TextMeshProUGUI text, GameObject personalScoreObject, CancellationToken token)
    {
        personalScoreObject.SetActive(true);
        text.color = personalRecordColor;
        Tween textTween = text.transform
            .DOPunchPosition(Vector3.forward * 15, 0.3f , 8, 0.8f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetAutoKill(false);
        Tween gameObjectTween = personalScoreObject.transform
            .DOPunchPosition(Vector3.forward * 15, 0.3f , 8, 0.8f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetAutoKill(false);
        await UniTask.WhenAll(textTween.ToUniTask(TweenCancelBehaviour.Complete, token),
            gameObjectTween.ToUniTask(TweenCancelBehaviour.Complete, token));
        
        textTween.Rewind();
        textTween.Kill();
        gameObjectTween.Rewind();
        gameObjectTween.Kill();
        
    }
}
