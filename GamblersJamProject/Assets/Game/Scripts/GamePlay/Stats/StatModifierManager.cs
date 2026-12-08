using System;
using System.Collections.Generic;

namespace Game.Scripts.GamePlay.Stats
{
    public class StatModifierManager
    {
        public event Action<StatsType> OnStatModified;
        private Dictionary<StatsType, List<StatModifier>> _statsModifiers = new ();
        private readonly object _lock = new();

        public long AddStat(StatsType type, float value, ModifierType modifierType, long? utcEndTimeInTicks = null)
        {
            lock (_lock)
            {
                if (!_statsModifiers.ContainsKey(type))
                {
                    _statsModifiers[type] = new List<StatModifier>();
                }

                long statsId = GameplayManager.Instance.IdGenerator.NextId();
                _statsModifiers[type].Add(new StatModifier(statsId, value, modifierType, utcEndTimeInTicks));
                OnStatModified?.Invoke(type);
                return statsId;
            }
        }

        public StatModifier GetStatModifier(StatsType type, long id)
        {
            lock (_lock)
            {
                if (!_statsModifiers.TryGetValue(type, out List<StatModifier> modifiers))
                {
                    return null;
                }
                long timeNowInTicks = DateTime.UtcNow.Ticks;
                foreach (StatModifier statModifier in modifiers)
                {
                    if (statModifier.ID != id)
                    {
                        continue;
                    }

                    if (statModifier.IsTimeEnded(timeNowInTicks))
                    {
                        return null;
                    }
                    return statModifier;
                }
                return null;
            }
        }

        public float GetStatWithModifiers(StatsType type, float baseValue)
        {
            lock (_lock)
            {
                float baseModifier = baseValue;

                if (!_statsModifiers.TryGetValue(type, out List<StatModifier> modifiers))
                {
                    return baseValue;
                }

                float flatValueSum = 0f;
                float basePercentSum = 0f;
                long timeNowInTicks = DateTime.UtcNow.Ticks;
                foreach (StatModifier statModifier in modifiers)
                {
                    if (statModifier.IsTimeEnded(timeNowInTicks))
                    {
                        continue;
                    }

                    switch (statModifier.Type)
                    {
                        case ModifierType.Flat:
                        {
                            flatValueSum += statModifier.Value;
                            break;
                        }
                        case ModifierType.Base:
                        {
                            baseModifier += statModifier.Value;
                            break;
                        }
                        case ModifierType.BasePercent:
                        {
                            basePercentSum += statModifier.Value;
                            break;
                        }
                    }
                }

                return baseModifier * basePercentSum + flatValueSum;
            }
        }

        public void RemoveTimeEndedEffects()
        {
            lock (_lock)
            {
                long timeNowInTicks = DateTime.UtcNow.Ticks;
                foreach (KeyValuePair<StatsType, List<StatModifier>> keyValuePair in _statsModifiers)
                {
                    List<StatModifier> toRemove = new ();
                    foreach (StatModifier statModifier in keyValuePair.Value)
                    {
                        if (statModifier.IsTimeEnded(timeNowInTicks))
                        {
                            toRemove.Add(statModifier);
                        }
                    }

                    foreach (StatModifier statModifier in toRemove)
                    {
                        _statsModifiers[keyValuePair.Key].Remove(statModifier);
                    }
                }
            }
        }
    }
}