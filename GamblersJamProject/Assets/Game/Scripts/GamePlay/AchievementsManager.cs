using System;
using UnityEngine;
using UnityEngine.Serialization;

[Serializable]
public class AchievementsDefinition
{
    public AchievementsRules[] AchievementsRules;
}

[Serializable]
public class AchievementsRules
{
    public string Name;
    public AchievementCompareRuleType AchivementComparationRuleType;
    public int Goal;
    public AchievementBoolean AchievementBoolean;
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

public class AchievementsManager : MonoBehaviour
{
    private static AchievementsManager Instance;
    
    public AchievementsDefinition[] AchievementsDefinitions;
    
    private void Awake()
    {
        Instance = this;
    }
}
