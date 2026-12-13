using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.GamePlay.Stats
{
    public class StatModifierManager
    {
        public event Action<StatsType> OnStatModified;
        private Dictionary<StatsType, List<StatModifier>> _statsModifiers = new ();
        private readonly object _lock = new();
        
        public long AddStat(StatsType type, float value, ModifierType modifierType, float? gameEndTimeInSeconds = null)
        {
            lock (_lock)
            {
                if (!_statsModifiers.ContainsKey(type))
                {
                    _statsModifiers[type] = new List<StatModifier>();
                }

                long statsId = GameplayManager.Instance.IdGenerator.NextId();
                _statsModifiers[type].Add(new StatModifier(statsId, value, modifierType, gameEndTimeInSeconds));
                OnStatModified?.Invoke(type);
                return statsId;
            }
        }

        public bool UpdateStat(long statId, StatsType type, float value, float? gameEndTimeInSeconds = null)
        {
            lock (_lock)
            {
                if (!_statsModifiers.TryGetValue(type, out List<StatModifier> modifiers))
                {
                    return false;
                }
                int indexToUpdate = -1;
                for (int i = 0; i < modifiers.Count; i++)
                {
                    if (modifiers[i].ID == statId)
                    {
                        indexToUpdate = i;
                        break;
                    }
                }

                if (indexToUpdate >= 0)
                {
                    StatModifier updatedStats = _statsModifiers[type][indexToUpdate];
                    float newTime = gameEndTimeInSeconds ?? 0L;
                    if (Mathf.Approximately(updatedStats.Value, value) && Mathf.Approximately(updatedStats.EndTime, newTime))
                    {
                        return true;
                    }
                    updatedStats.Value = value;
                    updatedStats.EndTime = newTime;
                    _statsModifiers[type][indexToUpdate] = updatedStats;
                    OnStatModified?.Invoke(type);
                    return true;
                }

                return false;
            }
        }

        public bool RemoveStat(StatsType type, long statId)
        {
            lock (_lock)
            {
                if (!_statsModifiers.TryGetValue(type, out List<StatModifier> modifiers))
                {
                    return false;
                }

                int toRemove = -1;
                for (int i = 0; i < modifiers.Count; i++)
                {
                    if (modifiers[i].ID == statId)
                    {
                        toRemove = i;
                        break;
                    }
                }

                if (toRemove < 0)
                {
                    return false;
                }
                _statsModifiers[type].RemoveAt(toRemove);
                OnStatModified?.Invoke(type);
                return true;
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

                return baseModifier + (baseModifier * basePercentSum) + flatValueSum;
            }
        }

        public void RemoveTimeEndedEffects()
        {
            lock (_lock)
            {
                float timeNow = GameplayManager.Instance.TotalGameTime;
                foreach (KeyValuePair<StatsType, List<StatModifier>> keyValuePair in _statsModifiers)
                {
                    HashSet<int> toRemove = new ();
                    for (int index = 0; index < keyValuePair.Value.Count; index++)
                    {
                        StatModifier statModifier = keyValuePair.Value[index];
                        if (statModifier.IsTimeEnded(timeNow))
                        {
                            toRemove.Add(index);
                        }
                    }

                    for (int i = _statsModifiers[keyValuePair.Key].Count - 1; i >= 0; i--)
                    {
                        if (toRemove.Contains(i))
                        {
                            _statsModifiers[keyValuePair.Key].RemoveAt(i);
                        }
                    }
                }
            }
        }
    }
}