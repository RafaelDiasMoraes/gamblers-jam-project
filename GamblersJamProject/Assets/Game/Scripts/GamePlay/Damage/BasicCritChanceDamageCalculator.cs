using UnityEngine;

namespace Game.Scripts.GamePlay.Damage
{
    public class BasicCritChanceDamageCalculator : IDamageCalculator
    {
        public DamageResult Calculate(float weaponDamage, float damageModifier, float critChance, float critDamage)
        {
            int critTier = Mathf.FloorToInt(critChance);
            float remainingCritChance = critChance - critTier;
            if (remainingCritChance > 0)
            {
                float randomValue = Random.Range(0f, 1f);
                if (randomValue <= remainingCritChance)
                {
                    critTier++;
                }
            }

            float totalDamage = weaponDamage * damageModifier * (1 + critTier * (critDamage - 1));
            return new DamageResult{TotalDamage = totalDamage, CritTier = critTier};
        }
    }
}