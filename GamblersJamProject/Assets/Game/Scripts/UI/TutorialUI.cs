using System;
using System.Collections;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI
{
    public class TutorialUI : MonoBaseUI
    {
        [SerializeField] private Image[] tutorialImages;
        [SerializeField] private Button nextTutorialButton;
        [SerializeField] private TextMeshProUGUI nextTutorialText;
        private UniTaskCompletionSource _completionSource;
        private int _currentTutorialIndex;

        private void Awake()
        {
            nextTutorialButton.onClick.AddListener(OnNextTutorial);
        }

        private void OnNextTutorial()
        {
            nextTutorialButton.interactable = false;
            NextTutorialTransition(destroyCancellationToken).Forget();
        }

        public override IEnumerator Close()
        {
            yield return base.Close();
            _completionSource?.TrySetResult();
        }

        private async UniTask NextTutorialTransition(CancellationToken token)
        {
            nextTutorialText.gameObject.SetActive(false);
            Image currentTutorialImage = tutorialImages[_currentTutorialIndex++];
            await currentTutorialImage.DOFade(0, 0.3f).WithCancellation(token);
            currentTutorialImage.gameObject.SetActive(false);
            if (_currentTutorialIndex >= tutorialImages.Length)
            {
                await Close();
                return;
            }

            currentTutorialImage = tutorialImages[_currentTutorialIndex];
            currentTutorialImage.color = new Color(currentTutorialImage.color.r, currentTutorialImage.color.g,
                currentTutorialImage.color.b, 0);
            currentTutorialImage.gameObject.SetActive(true);
            await currentTutorialImage.DOFade(1, 0.3f).WithCancellation(token);
            nextTutorialText.text = CurrentTutorialText();
            nextTutorialText.gameObject.SetActive(true);
            nextTutorialButton.interactable = true;
        }

        public async UniTask OpenAndWaitCloseAsync()
        {
            _completionSource = new UniTaskCompletionSource();
            tutorialImages[_currentTutorialIndex].gameObject.SetActive(true);
            nextTutorialText.text = CurrentTutorialText();
            nextTutorialText.gameObject.SetActive(true);
            await Open();
            await _completionSource.Task;
        }

        private string CurrentTutorialText()
        {
            return _currentTutorialIndex == tutorialImages.Length -1 ? "Click to close" : "Click to continue";
        }
    }
}