using System;
using Game.Scripts.GamePlay.Weapons;
using UnityEngine;

namespace Game.Scripts.GamePlay.Projectile
{
    public static class ProjectileUtility
    {
        private const float SideBySideSpreadMaxHorizontalDistance = 5f;
        private const float SideBySideSpreadDefaultHorizontalDistance = 1.5f;
        private const float ConeSpreadMaxAngle = 100f;
        private const float ConeSpreadDefaultAngle = 15f;
        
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