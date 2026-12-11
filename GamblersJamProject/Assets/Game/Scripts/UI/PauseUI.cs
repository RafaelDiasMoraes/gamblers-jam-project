using System;
using System.Collections;
using System.Collections.Generic;
using Game.Scripts.GamePlay;
using UnityEngine;

public class PauseUI : MonoBaseUI
{
    [SerializeField]
    private Transform achievementsContainer;
    [SerializeField]
    private AchievementElement _achievementElementTemplate;

    private List<AchievementElement> _achievementElements = new List<AchievementElement>();
    

    public void UpdateAchievements()
    {
        for (int i = 0; i < AchievementsManager.Instance.achievementsDefinitions.Length; i++)
        {
            var achievement = AchievementsManager.Instance.achievementsDefinitions[i];
            if (!achievement.IsCompleted)
            {
                continue;
            }
            AchievementElement achievementElement = null;
            if (i >= _achievementElements.Count)
            {
                 achievementElement = Instantiate(_achievementElementTemplate, achievementsContainer);
                _achievementElements.Add(achievementElement);
            }
            else
            {
                achievementElement = _achievementElements[i];
            }
            achievementElement.SetData(achievement.AchievementName, achievement.Icon);
            achievementElement.gameObject.SetActive(true);
        }

        for (int i = AchievementsManager.Instance.achievementsDefinitions.Length; i < _achievementElements.Count; i++)
        {
            _achievementElements[i].gameObject.SetActive(false);
        }
    }
    
    public void ClosePauseUI()
    {
        StartCoroutine(Close());
    }
    
    public void RestartGame()
    {
        StartCoroutine(Close());
        GameplayManager.Instance.ResetGame();
    }

    public override IEnumerator Open()
    {
        UpdateAchievements();
        return base.Open();
    }

    public override IEnumerator Close()
    {
        yield return base.Close();
        
        GameplayManager.Instance.IsPaused = false;
        
        yield return null;
    }
}
