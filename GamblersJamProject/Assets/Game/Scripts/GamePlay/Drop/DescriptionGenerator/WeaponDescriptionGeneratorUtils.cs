using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Game.Scripts.GamePlay.Projectile;
using Game.Scripts.GamePlay.Weapons;
using UnityEngine;

namespace Game.Scripts.GamePlay.Drop.DescriptionGenerator
{
    public static class WeaponDescriptionGeneratorUtils
    {

        public static string GetWeaponLevelDataDescription(WeaponLevelData weaponLevelData, WeaponLevelData compareLevelData)
        {
            List<string> texts = new();
            ProjectTileDataInfo projectileDataInfo = new (weaponLevelData.projectileData);
            ProjectTileDataInfo compareProjectileDataInfo = compareLevelData != null ? new (compareLevelData.projectileData) : null;
            texts.Add(projectileDataInfo.GetProjectileText(compareProjectileDataInfo));
            texts.Add(GetText("Cooldown: {0}", weaponLevelData.cooldown, compareLevelData?.cooldown));
            texts.Add(GetText("Multishot: {0}", weaponLevelData.baseMultishot, compareLevelData?.baseMultishot));
            return string.Join(Environment.NewLine, texts.Where(value => !string.IsNullOrEmpty(value)));
        }
        
        private static string GetText(string textPattern, float currentValue, float? compareValue = 0, bool isCompare = false)
        {
            compareValue ??= 0;
            string compareValueText = compareValue.Value.ToString("0.##", CultureInfo.InvariantCulture);
            string currentValueText = currentValue.ToString("0.##", CultureInfo.InvariantCulture);
            string valueText = currentValue > 0 ? string.Format(textPattern, currentValueText) : string.Empty;

            if (currentValue > 0)
            {
                if (isCompare && compareValue == 0)
                {
                    valueText = TextGeneratorUtils.LoseTextStrikeThrough(string.Format(textPattern, currentValueText));
                }else if (compareValue.Value > currentValue)
                {
                    valueText = string.Format(textPattern, $"{TextGeneratorUtils.LoseTextStrikeThrough(currentValueText)} {TextGeneratorUtils.GainText(compareValueText)}");
                }
            }else if (compareValue.Value > 0)
            {
                valueText = TextGeneratorUtils.GainText(string.Format(textPattern, compareValueText));
            }

            return valueText;
        }
        
        private class ProjectTileDataInfo
        {
            private float Speed {get;}
            private int Pierce {get;}
            private float TotalDirectDamage { get;}
            private float TotalAoeDamage { get;}
            private float MaxAoeRadius { get;}
            private int TotalSplitAmount { get;}
            private int MaxRicochetAmount { get;}
            public ProjectTileDataInfo(ProjectileData data)
            {
                Speed = data.speed;
                Pierce = data.pierceValue;
                foreach (ProjectileEffectData effect in data.projectileEffects)    
                {
                    switch (effect)
                    {
                        case DealDamageProjectileEffectData dealDamageEffect:
                        {
                            TotalDirectDamage += dealDamageEffect.damage;
                            break;
                        }
                        case AoeDamageProjectileEffectData aoeDamageEffect:
                        {
                            TotalAoeDamage += aoeDamageEffect.damage;
                            MaxAoeRadius = Mathf.Max(aoeDamageEffect.radius, MaxAoeRadius);
                            break;
                        }
                        case SplitProjectileEffectData splitEffect:
                        {
                            TotalSplitAmount += splitEffect.quantity;
                         break;   
                        }
                        case RicochetProjectileEffectData ricochetEffect:
                        {
                            MaxRicochetAmount = Mathf.Max(ricochetEffect.bounces, MaxRicochetAmount);
                            break;
                        }
                    }
                }
            }
            
            public string GetProjectileText(ProjectTileDataInfo dataInfo)
            {
                bool isCompare = dataInfo != null;
                List<string> text = new ()
                {
                    GetText("Damage: {0}", TotalDirectDamage, dataInfo?.TotalDirectDamage, isCompare),
                    $"{GetText("AOE Damage: {0}", TotalAoeDamage, dataInfo?.TotalAoeDamage, isCompare)}" +
                    $"{GetText(" in {0} radius", MaxAoeRadius,  dataInfo?.MaxAoeRadius, isCompare)}",
                    GetText("Speed: {0}",  Speed, dataInfo?.Speed, isCompare),
                    GetText("Pierce: {0}", Pierce, dataInfo?.Pierce, isCompare),
                    GetText("Split {0} times", TotalSplitAmount,  dataInfo?.TotalSplitAmount, isCompare),
                    GetText("Ricochet {0} times", MaxRicochetAmount, dataInfo?.MaxRicochetAmount, isCompare),
                };
                return string.Join(Environment.NewLine, text.Where(value => !string.IsNullOrEmpty(value)));
            }
        }
        

    }
}