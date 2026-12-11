using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.GamePlay.Weapons;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Scripts.GamePlay.Projectile
{
    public static class ProjectileUtility
    {
        public const int MultipleProjectileFireIntervalMs = 150;
        
        private const float SideBySideSpreadMaxHorizontalDistance = 5f;
        private const float SideBySideSpreadDefaultHorizontalDistance = 1.5f;
        private const float ConeSpreadMaxAngle = 100f;
        private const float ConeSpreadDefaultAngle = 15f;

        public static async UniTask AttackWithProjectile(bool isEnemyProjectile, Transform originPositionTransform, 
            Vector3 targetPosition, WeaponLevelData weaponCurrentLevelData, CancellationToken cancellationToken)
        {
            var hitDirection = (targetPosition - originPositionTransform.position).normalized;
            var weaponProjectileData = weaponCurrentLevelData.projectileData;

            if (weaponCurrentLevelData.spreadType is SpreadType.Linear)
            {
                for (int i = 0; i < weaponCurrentLevelData.baseMultishot; i++)
                {
                    var projectile = Object.Instantiate(weaponProjectileData.projectilePrefab,
                        originPositionTransform.position, Quaternion.identity);
                    projectile.InitializeProjectile(hitDirection, weaponProjectileData, isEnemyProjectile);
                    await UniTask.Delay(MultipleProjectileFireIntervalMs,
                        cancellationToken: cancellationToken);
                }
            }
            else
            {
                var projectileSpreadData = CalculateProjectileSpread(weaponCurrentLevelData.spreadType,
                    weaponCurrentLevelData.baseMultishot, originPositionTransform.position, hitDirection);
                foreach (var (originPoint, targetDirection) in projectileSpreadData)
                {
                    var projectile = Object.Instantiate(weaponProjectileData.projectilePrefab, originPoint,
                        Quaternion.identity);
                    projectile.InitializeProjectile(targetDirection, weaponProjectileData, isEnemyProjectile);
                }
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