using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Scripts.GamePlay.Damage
{
    public class PseudoRandomDistDamageCalculator : IDamageCalculator
    {
        private int _nonExtraCritCount = 0;
        public DamageResult Calculate(float weaponDamage, float damageModifier, float critChance, float critDamage)
        {
            int critTier = Mathf.FloorToInt(critChance);
            float remainingCritChance = critChance - critTier;
            float c = CalculateC(remainingCritChance, 30);
            remainingCritChance = Mathf.Min(1f, c * (_nonExtraCritCount + 1));
            if (remainingCritChance > 0)
            {
                float randomValue = Random.Range(0f, 1f);
                if (randomValue <= remainingCritChance)
                {
                    critTier++;
                    _nonExtraCritCount = 0;
                }
                else
                {
                    _nonExtraCritCount++;
                }
            }

            float totalDamage = weaponDamage * damageModifier * (1 + critTier * (critDamage - 1));
            return new DamageResult{TotalDamage = totalDamage, CritTier = critTier};
        }

        private static float CalculateC(float critChance, int iterations = 60)
        {
            if (critChance <= 0f || critChance >= 1f)
            {
                return Mathf.Clamp(critChance, 0f, 1f);
            }
            int average = Mathf.FloorToInt(1/critChance);
            float min = 0;
            float max = 1;

            for (int i = 0; i < iterations; i++)
            {
                float mid = (min + max) / 2f;
                float midAverage = GetAverageCountToChance(mid);

                if (midAverage > average)
                {
                    min = mid;
                }
                else
                {
                    max = mid;
                }
            }
            
            return (min + max) / 2f;
        }

        private static float GetAverageCountToChance(float chance)
        {
            float probabilityToHit = 1f;
            float average = 0;
            int attacks = 1;
            while (probabilityToHit > 0)
            {
                average += probabilityToHit;

                float chanceToHit = Mathf.Min(1f, chance * attacks);
                probabilityToHit *= 1f - chanceToHit;
                attacks++;
            }
            return average;
        }
    }
}