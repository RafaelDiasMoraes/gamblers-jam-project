using System;
using Game.Scripts.GamePlay.Weapons;
using UnityEngine;

namespace Game.Scripts.GamePlay.Projectile
{
    public static class ProjectileUtility
    {
        private const float SideBySideSpreadMaxHorizontalDistance = 5f;
        private const float SideBySideSpreadDefaultHorizontalDistance = 1.5f;
        
        public static (Vector3 originPoint, Vector3 targetPoint)[] CalculateProjectileSpread(SpreadType spreadType,
            int projectileCount, Vector3 originalOriginPoint, Vector3 originalTargetPoint)
        {
            var projectileTrajectories = new (Vector3 originPoint, Vector3 targetPoint)[projectileCount];
            switch (spreadType)
            {
                case SpreadType.SideBySide:
                {
                    var horizontalDistance = Mathf.Min(SideBySideSpreadDefaultHorizontalDistance,
                        SideBySideSpreadMaxHorizontalDistance / projectileCount);
                    float furthestLeftPosition = -horizontalDistance * projectileCount / 2;
                    var targetDirection = (originalTargetPoint - originalOriginPoint).normalized;
                    var perpendicularDirection = new Vector3()
                    {
                        x = -targetDirection.z,
                        y = targetDirection.y,
                        z = targetDirection.x
                    };
                    for (int i = 0; i < projectileTrajectories.Length; i++)
                    {
                        var offset = perpendicularDirection * (i * horizontalDistance + furthestLeftPosition);
                        var newOriginPoint = originalOriginPoint + offset;
                        var newDirection = originalTargetPoint + offset;
                        projectileTrajectories[i] = (newOriginPoint, newDirection);
                    }
                    break;
                }
                case SpreadType.Cone:
                {
                    break;
                }
                case SpreadType.Circular:
                {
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