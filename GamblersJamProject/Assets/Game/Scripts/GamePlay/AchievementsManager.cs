using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[Serializable]
public class AchievementsDefinition
{
    public string AchievementName;
    public Sprite Icon;
    public bool glitched;
    
    public AchievementsRules[] AchievementsRules;
    public AchievementsRules VisibilityRule;

    public bool IsCompleted
    {
        get => PlayerPrefs.GetInt(AchievementName) != 0;
        set => PlayerPrefs.SetInt(AchievementName, value ? 1 : 0);
    }
    
    public bool IsVisible
    {
        get => PlayerPrefs.GetInt(AchievementName + "Visible") != 0;
        set => PlayerPrefs.SetInt(AchievementName + "Visible", value ? 1 : 0);
    }
}

[Serializable]
public class AchievementsRules
{
    public AchievementType AchievementType;
    public AchievementCompareRuleType AchivementComparationRuleType;
    public float Goal;
    public AchievementBoolean AchievementBoolean;
}

public enum AchievementType
{
    KillEnemies,
    KillEnemiesInOneGame,
    SurviveForXTime,
    EquipXItemsInOneGame,
    Timer,
    Equip,
    HighestScore,
}
public enum AchievementBoolean
{
    None,
    And,
    Or
}
public enum AchievementCompareRuleType
{
    Equal,
    NotEqual,
    GreaterThan,
    GreaterThanOrEqual,
    LessThan,  
    LessThanOrEqual
}

public class AchievementsManager : MonoBehaviour, IResetComponent
{
    public static AchievementsManager Instance;
    
    [SerializeField]
    public AchievementsDefinition[] achievementsDefinitions;
    
    [SerializeField]
    private Dictionary<AchievementType, float> achievementsDefaultValues = new Dictionary<AchievementType, float>();
    
    private Dictionary<AchievementType, float> achievementsDictionary = new Dictionary<AchievementType, float>();
    
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        GameplayManager.Instance.OnEnemyDied += OnEnemyDiedEvent;
        ResetComponent();
        VerifyAchievements();
    }

    private void OnEnemyDiedEvent(EnemyCharacterController enemyCharacterController)
    {
        AddToGoal(AchievementType.KillEnemies, 1);
        AddToGoal(AchievementType.KillEnemiesInOneGame, 1);
    }

    public void ResetComponent()
    {
        achievementsDictionary.Clear();

        foreach (var achievementsDefaultValue in achievementsDefaultValues)
        {
            achievementsDictionary.Add(achievementsDefaultValue.Key, achievementsDefaultValue.Value);
        } 
    }

    public void UpdateGoal(AchievementType achievementType, float goal)
    {
        achievementsDictionary[achievementType] = goal;
        VerifyAchievements();
    }

    public void AddToGoal(AchievementType achievementType, float goal)
    {
        achievementsDictionary[achievementType] += goal;
        VerifyAchievements();
    }
    
    public void VerifyAchievements()
    {
        for (int i = 0; i < achievementsDefinitions.Length; i++)
        {
            if (VerifyAchievement(achievementsDefinitions[i]))
            {
                achievementsDefinitions[i].IsCompleted = true;
            }

            if (VerifyAchievementVisible(achievementsDefinitions[i]))
            {
                achievementsDefinitions[i].IsVisible = true;
            }
        }
    }

    bool VerifyAchievementVisible(AchievementsDefinition achievement)
    {
        return VerifyRules(achievement.VisibilityRule);
    }

    bool VerifyAchievement(AchievementsDefinition achievementsDefinition)
    {
        foreach (AchievementsRules achievementsRules in achievementsDefinition.AchievementsRules)
        {
            if (VerifyRules(achievementsRules))
            {
            
            }
            else if( achievementsRules.AchievementBoolean == AchievementBoolean.Or)
            {
              
            }
            else
            {
                return false;
            }
        }

        return true;
    }

    bool VerifyRules(AchievementsRules achievementsRules)
    {
        switch (achievementsRules.AchivementComparationRuleType)
        {
            case AchievementCompareRuleType.Equal:
                return Mathf.Approximately(achievementsDictionary[achievementsRules.AchievementType], achievementsRules.Goal);
            case AchievementCompareRuleType.NotEqual:
                return !Mathf.Approximately(achievementsDictionary[achievementsRules.AchievementType], achievementsRules.Goal);
            case AchievementCompareRuleType.GreaterThan:
                return achievementsDictionary[achievementsRules.AchievementType] > achievementsRules.Goal;
            case AchievementCompareRuleType.GreaterThanOrEqual:
                return achievementsDictionary[achievementsRules.AchievementType] >= achievementsRules.Goal;
            case AchievementCompareRuleType.LessThan:
                return achievementsDictionary[achievementsRules.AchievementType] < achievementsRules.Goal;
            case AchievementCompareRuleType.LessThanOrEqual:
                return achievementsDictionary[achievementsRules.AchievementType] <= achievementsRules.Goal;
        }

        return false;
    }

 
}
