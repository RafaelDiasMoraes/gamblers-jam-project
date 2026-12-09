using System;
using UnityEngine;

namespace Game.Scripts.GamePlay.Items.PassiveItems.PassiveItemLevels
{
    public static class ConditionUtils
    {
        public static bool CheckConditions(ConditionType type, float valueA, float valueB)
        {
            switch (type)
            {
                case ConditionType.Equal:
                    return Mathf.Approximately(valueA, valueB);
                case ConditionType.NotEqual:
                    return !Mathf.Approximately(valueA, valueB);
                case ConditionType.LessThan:
                    return valueA < valueB;
                case ConditionType.LessThanOrEqual:
                    return  valueA <= valueB;
                case ConditionType.GreaterThan:
                    return valueA > valueB;
                case ConditionType.GreaterThanOrEqual:
                    return valueA >= valueB;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }
    }
}