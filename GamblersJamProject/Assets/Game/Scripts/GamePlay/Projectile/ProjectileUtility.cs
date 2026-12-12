using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Core;
using Game.Scripts.GamePlay.Inventory;
using Game.Scripts.GamePlay.Weapons;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Game.Scripts.GamePlay.Projectile
{
    public static class ProjectileUtility
    {
        public const int MultipleProjectileFireTotalTime = 600;
        public const int DefaultMultipleProjectileFireIntervalMs = 150;
        
        private const float SideBySideSpreadMaxHorizontalDistance = 5f;
        private const float SideBySideSpreadDefaultHorizontalDistance = 1.5f;
        private const float ConeSpreadMaxAngle = 100f;
        private const float ConeSpreadDefaultAngle = 15f;

        public static int CalculateProjectileShotsCountForWeapons(IReadOnlyCollection<IItem> weapons)
        {
            int total = 0;
            foreach (var item in weapons)
            {
                if (item is not WeaponItem weapon || weapon.CurrentCooldown > 0)
                {
                    continue;
                }
                var weaponLevelData = weapon.WeaponData.weaponLevels[weapon.CurrentLevel];
                total += weaponLevelData.spreadType is SpreadType.Linear or SpreadType.LinearWithSpread ? weaponLevelData.baseMultishot : 1;
            }
            return total;
        }
        
        public static async UniTask AttackWithProjectile(bool isEnemyProjectile, Transform originPositionTransform, 
            Vector3 targetPosition, WeaponData weaponData, WeaponLevelData weaponCurrentLevelData, int projectileIntervalMs, CharacterStats characterStats,
            CancellationToken cancellationToken)
        {
            var hitDirection = weaponCurrentLevelData.useFixedRotation
                ? Vector3.forward
                : (targetPosition - originPositionTransform.position).normalized.ToXZPlane();
            Vector3 playerProjectileOffset = isEnemyProjectile || weaponCurrentLevelData.useFixedRotation
                ? Vector3.zero
                : hitDirection * 0.5f;
            var weaponProjectileData = weaponCurrentLevelData.projectileData;
            if (weaponCurrentLevelData.spreadType is SpreadType.Linear or SpreadType.LinearWithSpread)
            {
                for (int i = 0; i < weaponCurrentLevelData.baseMultishot; i++)
                {
                    var targetDirection = hitDirection;
                    if (i > 0 && weaponCurrentLevelData.spreadType is SpreadType.LinearWithSpread)
                    {
                        int spreadCoefficient = i * 3;
                        targetDirection = Quaternion.AngleAxis(Random.Range(-spreadCoefficient, spreadCoefficient), Vector3.up) * hitDirection;
                    }
                    var projectile = Object.Instantiate(weaponProjectileData.projectilePrefab,
                        originPositionTransform.position + playerProjectileOffset, Quaternion.FromToRotation(Vector3.forward, targetDirection));
                    projectile.InitializeProjectile(targetDirection, weaponProjectileData, isEnemyProjectile, characterStats);
                    
                    SoundManager.Instance.PlayWeaponSound(characterStats.transform, weaponData);
                    
                    await UniTask.Delay(projectileIntervalMs, cancellationToken: cancellationToken);
                }
            }
            else
            {
                var projectileSpreadData = CalculateProjectileSpread(weaponCurrentLevelData.spreadType,
                    weaponCurrentLevelData.baseMultishot, originPositionTransform.position + playerProjectileOffset, hitDirection);
                foreach (var (originPoint, targetDirection) in projectileSpreadData)
                {
                    var projectile = Object.Instantiate(weaponProjectileData.projectilePrefab, originPoint,
                        Quaternion.FromToRotation(Vector3.forward, targetDirection));
                    projectile.InitializeProjectile(targetDirection, weaponProjectileData, isEnemyProjectile, characterStats);
                }
                
                SoundManager.Instance.PlayWeaponSound(characterStats.transform, weaponData);
            }
        }
        
        public static (Vector3 originPoint, Vector3 targetDirection)[] CalculateProjectileSpread(SpreadType spreadType,
            int projectileCount, Vector3 originalOriginPoint, Vector3 originalDirection)
        {
            var projectileTrajectories = new (Vector3 originPoint, Vector3 targetDirection)[projectileCount];
            switch (spreadType)
            {
                case SpreadType.SideBySide:
                {
                    var horizontalDistance = Mathf.Min(SideBySideSpreadDefaultHorizontalDistance,
                        SideBySideSpreadMaxHorizontalDistance / projectileCount);
                    float furthestLeftPosition = -horizontalDistance * projectileCount / 2;
                    var perpendicularDirection = new Vector3()
                    {
                        x = -originalDirection.z,
                        y = originalDirection.y,
                        z = originalDirection.x
                    };
                    for (int i = 0; i < projectileTrajectories.Length; i++)
                    {
                        var offset = perpendicularDirection * (i * horizontalDistance + furthestLeftPosition);
                        var newOriginPoint = originalOriginPoint + offset;
                        projectileTrajectories[i] = (newOriginPoint, originalDirection);
                    }
                    break;
                }
                case SpreadType.Cone:
                {
                    var coneAngle = Mathf.Min(ConeSpreadDefaultAngle, ConeSpreadMaxAngle / projectileCount);
                    float furthestAngle = -coneAngle * projectileCount / 2;
                    for (int i = 0; i < projectileTrajectories.Length; i++)
                    {
                        var newDirection = Quaternion.AngleAxis(i * coneAngle + furthestAngle, Vector3.up) *
                                              originalDirection;
                        projectileTrajectories[i] = (originalOriginPoint, newDirection);
                    }
                    break;
                }
                case SpreadType.Circular:
                {
                    var angle = 360 / projectileCount;
                    for (int i = 0; i < projectileTrajectories.Length; i++)
                    {
                        var newDirection = Quaternion.AngleAxis(i * angle, Vector3.up) * originalDirection;
                        projectileTrajectories[i] = (originalOriginPoint, newDirection);
                    }
                    break;
                }
                default:
                {
                    throw new ArgumentOutOfRangeException(nameof(spreadType), spreadType, null);
                }
            }
            return projectileTrajectories;
        }
    }
}