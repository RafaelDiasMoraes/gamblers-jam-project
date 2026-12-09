using System;

namespace Game.Scripts.GamePlay.Items.PassiveItems.PassiveItemLevels
{
    public static class PassiveItemFactory
    {

        public static IPassiveItemEffectTrigger CreateEffectTrigger(PassiveItemEffectTriggerData levelData)
        {
            switch (levelData.triggerType)
            {
                case EffectTriggerType.Static:
                {
                    return new StaticPassiveItemEffectTrigger(levelData.effects);
                }
                case EffectTriggerType.OnHurt:
                {
                    return new OnHurtPassiveItemEffectTrigger(levelData.effects);
                }
                case EffectTriggerType.OnHit:
                {
                    return new OnHitPassiveItemEffectTrigger(levelData.effects, (int)levelData.triggerParams[0]);
                }
                case EffectTriggerType.OnLifeThreshold:
                {
                    int conditionTypeEnumInt = (int)levelData.triggerParams[1];
                    if (conditionTypeEnumInt > Enum.GetNames(typeof(ConditionType)).Length)
                    {
                        throw new Exception("Condition type out of range: " + conditionTypeEnumInt);
                    }
                    ConditionType triggerConditionType = (ConditionType)levelData.triggerParams[1];
                    return new OnLifeThresholdEffectTrigger(levelData.effects, levelData.triggerParams[0], triggerConditionType);
                }
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}