using System;
using Game.Scripts.GamePlay.Items.PassiveItems.PassiveItemLevels;
using Game.Scripts.GamePlay.Stats;
using UnityEngine;

namespace Game.Scripts.GamePlay.Items.PassiveItems
{
    [CreateAssetMenu(fileName = "PassiveItemEffectTriggerData", menuName = "Item/PassiveItemEffectTriggerData")]
    public class PassiveItemEffectTriggerData : ScriptableObject
    {
        [SerializeField]
        public EffectTriggerType triggerType;
        [Tooltip("To use ConditionType use Equal = 0, NotEqual = 1, LessThan = 2, LessThanOrEqual = 3, GreaterThan = 4, GreaterThanOrEqual = 5")]
        public float[] triggerParams;
        public PassiveItemEffectDataValues[] effects;
    }

    [Serializable]
    public class PassiveItemEffectDataValues
    {
        public PassiveItemEffectData effect;
        public ModifierType modifierType;
        public float effectParam;
        public float durationInSeconds;


        public long ApplyEffect(PlayerCharacterController playerCharacterController, long effectId)
        {
            StatsType statsType = effect.effectStatsType;

            float? duration = durationInSeconds <= 0
                ? null
                : GameplayManager.Instance.TotalGameTime + durationInSeconds;
            bool updated = false;
            StatModifierManager statsModifierManager = playerCharacterController.CharacterStats.StatModifierManager;
            if (effectId > 0)
            {
                updated = statsModifierManager.UpdateStat(effectId, statsType, effectParam, duration);
            }

            if (!updated)
            {
                effectId = statsModifierManager.AddStat(statsType, effectParam, modifierType, duration);
            }
            return effectId;
        }
    }
}