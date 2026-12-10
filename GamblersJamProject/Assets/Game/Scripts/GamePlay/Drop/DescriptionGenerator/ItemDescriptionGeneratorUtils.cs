using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Game.Scripts.GamePlay.Items.PassiveItems;
using Game.Scripts.GamePlay.Items.PassiveItems.PassiveItemLevels;
using Game.Scripts.GamePlay.Stats;
using UnityEngine;

namespace Game.Scripts.GamePlay.Items.DescriptionGenerator
{
    public static class ItemDescriptionGeneratorUtils
    {
        private static readonly string LoseColor = "#eb3d34";
        private static readonly string GainColor = "#6beb34";
        public static string GetComparativePassiveItemEffectTriggerDataText(PassiveItemEffectTriggerData data1, PassiveItemEffectTriggerData data2)
        {
            if (data1 == null)
            {
                return GetSinglePassiveItemEffectTriggerDataText(data2);
            }

            if (data2 == null)
            {
                return GetSinglePassiveItemEffectTriggerDataText(data1);
            }
            List<string> effectsTexts = new();
            int maxEffectSize = data1.effects.Length > data2.effects.Length ? data1.effects.Length : data2.effects.Length;
            for (int i = 0; i < maxEffectSize; i++)
            {
                PassiveItemEffectDataValues effectData1 = i >= data1.effects.Length ? null : data1.effects[i];
                PassiveItemEffectDataValues effectData2 = i >= data2.effects.Length ? null : data2.effects[i];
                effectsTexts.Add(GetComparePassiveItemEffectData(effectData1, effectData2));
            }
            return
                $"{GetComparePassiveItemEffectTriggerText(data1.triggerType, data1.triggerParams, data2.triggerType, data2.triggerParams)} " +
                $"{string.Join(Environment.NewLine, effectsTexts)}";
        }
        public static string GetSinglePassiveItemEffectTriggerDataText(PassiveItemEffectTriggerData data)
        {
            string[] effectsText = data.effects.Select(GetSinglePassiveItemEffectData).ToArray();
            return $"{GetPassiveItemEffectTriggerText(data.triggerType, data.triggerParams)} {string.Join(Environment.NewLine, effectsText)}";
        }

        public static string GetSinglePassiveItemEffectData(PassiveItemEffectDataValues data)
        {
            return GetSinglePassiveItemEffectData(data.effect.effectStatsType, data.effectParam, data.modifierType,
                data.durationInSeconds);
        }

        public static string GetSinglePassiveItemEffectData(StatsType effectType, float effectParam, ModifierType effectModifierType, float duration)
        {
            string effectModifier = effectParam > 0 ? "Gain" : "Lose";
            string modifierText = GetEffectModifierText(effectModifierType, effectParam, IsPercentageValue(effectType));
            string durationText = duration > 0 ? $" for {duration} seconds" : string.Empty;
            return string.Format(GetPassiveItemEffectFormatText(effectType), effectModifier, modifierText, durationText);
        }

        private static bool IsPercentageValue(StatsType statsType)
        {
            return statsType == StatsType.PercentDamage || statsType == StatsType.CriticalChance;
        }

        public static string GetComparePassiveItemEffectData(PassiveItemEffectDataValues data1,
            PassiveItemEffectDataValues data2)
        {
            if (data1 == null)
            {
                return $"<color={GainColor}>{GetSinglePassiveItemEffectData(data2)}";
            }

            if (data2 == null)
            {
                return $"<color={LoseColor}>{GetSinglePassiveItemEffectData(data1)}";
            }
            if (data1.effect.effectStatsType != data2.effect.effectStatsType)
            {
                return $"<color={LoseColor}><s>{GetSinglePassiveItemEffectData(data1)}</s></color> " +
                       $"<color={GainColor}>{GetSinglePassiveItemEffectData(data2)}</color>";
            }

            bool isData1ValuePositive = data1.effectParam > 0;
            bool isData2ValuePositive = data2.effectParam > 0;
            string effectModifier = isData1ValuePositive ? "Gain" : "Lose";
            if (isData2ValuePositive != isData1ValuePositive)
            {
                string data2EffectModifier = isData2ValuePositive ? "Gain" : "Lose";
                effectModifier = $"<color={LoseColor}><s>{effectModifier}</s></color> <color={GainColor}>{data2EffectModifier}</color>";
            }

            string modifierText = GetEffectModifierText(data1.modifierType, data1.effectParam,
                IsPercentageValue(data1.effect.effectStatsType));
            if (!Mathf.Approximately(data1.effectParam, data2.effectParam))
            {
                string data2ModifierText = GetEffectModifierText(data2.modifierType, data2.effectParam,
                    IsPercentageValue(data2.effect.effectStatsType));
                modifierText = $"<color={LoseColor}><s>{modifierText}</s></color> <color={GainColor}>{data2ModifierText}</color>";
            }
            string durationText = data1.durationInSeconds > 0 ? $" for {data1.durationInSeconds} seconds" : string.Empty;
            if (!Mathf.Approximately(data1.durationInSeconds, data2.durationInSeconds))
            {
                string data2DurationText = data2.durationInSeconds > 0 ? $" for {data2.durationInSeconds} seconds" : string.Empty;
                durationText = $"<color={LoseColor}><s>{durationText}</s></color> <color={GainColor}>{data2DurationText}</color>";
            }
            return string.Format(GetPassiveItemEffectFormatText(data1.effect.effectStatsType), effectModifier, modifierText, durationText);
        }

        private static string GetPassiveItemEffectFormatText(StatsType statsType)
        {
            switch (statsType)
            {
                case StatsType.Health:
                    return "{0} {1} Max Health{2}";
                case StatsType.HealthRegen:
                    return  "{0} {1} Health Regen{2}";
                case StatsType.Speed:
                    return "{0} {1} Speed{2}";
                case StatsType.PercentDamage:
                    return "{0} {1} Damage{2}";
                case StatsType.CriticalChance:
                    return "{0} {1} Critical Chance{2}";
                case StatsType.CriticalDamage:
                    return  "{0} {1} Critical Damage{2}";
                case StatsType.AttackSpeed:
                    return  "{0} {1} Attack Speed{2}";
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private static string GetEffectModifierText(ModifierType modifierType, float value, bool isPercent = false)
        {
            value = Math.Abs(value);
            string valueToText = isPercent || modifierType == ModifierType.BasePercent ? Math.Abs(value).ToString("0%", CultureInfo.InvariantCulture) : value.ToString(CultureInfo.InvariantCulture);
            return modifierType switch
            {
                ModifierType.Flat => $"{valueToText}",
                ModifierType.Base => $"{valueToText} Base",
                ModifierType.BasePercent => $"{valueToText} of Base",
                _ => throw new ArgumentOutOfRangeException(nameof(modifierType), modifierType, null)
            };
        }

        public static string GetComparePassiveItemEffectTriggerText(EffectTriggerType effectTriggerType1, float[] parameters1,
            EffectTriggerType effectTriggerType2, float[] parameters2)
        {
            if (effectTriggerType1 == effectTriggerType2)
            {
                if (parameters1.SequenceEqual(parameters2))
                {
                    return GetPassiveItemEffectTriggerText(effectTriggerType1, parameters1);
                }
                switch (effectTriggerType1)
                {
                    case EffectTriggerType.OnLifeThreshold:
                    case EffectTriggerType.OnHit:
                    {

                        return $"<s>{GetPassiveItemEffectTriggerText(effectTriggerType1, parameters1)}</s> " +
                               $"{GetPassiveItemEffectTriggerText(effectTriggerType1, parameters2)}";
                    }
                    default:
                        return GetPassiveItemEffectTriggerText(EffectTriggerType.OnHit, parameters1);
                }
            }
            else
            {
                return $"<s>{GetPassiveItemEffectTriggerText(effectTriggerType1, parameters1)}</s> " +
                       $"{GetPassiveItemEffectTriggerText(effectTriggerType2, parameters2)}";
            }
        }

        public static string GetPassiveItemEffectTriggerText(EffectTriggerType triggerType, float[] parameters)
        {
            switch (triggerType)
            {
                case EffectTriggerType.Static:
                {
                    return "Passive:";
                }
                case EffectTriggerType.OnHurt:
                {
                    return "On hurt:";
                }
                case EffectTriggerType.OnHit:
                {
                    int amount = (int)parameters[0];
                    return amount <= 1 ? "On hit enemy:" : $"On hit enemies {amount} in a row:";
                }
                case EffectTriggerType.OnLifeThreshold:
                {
                    int conditionTypeEnumInt = (int)parameters[1];
                    if (conditionTypeEnumInt > Enum.GetNames(typeof(ConditionType)).Length)
                    {
                        throw new Exception("Condition type out of range:" + conditionTypeEnumInt);
                    }
                    ConditionType triggerConditionType = (ConditionType)conditionTypeEnumInt;
                    string percentString = parameters[0].ToString("P0", CultureInfo.InvariantCulture);
                    return $"When health is {ConditionTypeToString(triggerConditionType)} as {percentString}";
                }
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private static string ConditionTypeToString(ConditionType conditionType)
        {
            return conditionType switch
            {
                ConditionType.Equal => "Equal",
                ConditionType.NotEqual => "Not Equal",
                ConditionType.LessThan => "Less Than",
                ConditionType.LessThanOrEqual => "Less Than Or Equal",
                ConditionType.GreaterThan => "Greater Than",
                ConditionType.GreaterThanOrEqual => "Greater Than Or Equal",
                _ => throw new ArgumentOutOfRangeException(nameof(conditionType), conditionType, null)
            };
        }
    }
}