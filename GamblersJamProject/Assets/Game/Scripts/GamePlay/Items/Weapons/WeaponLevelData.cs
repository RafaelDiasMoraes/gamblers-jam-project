using Game.Scripts.GamePlay.Projectile;
using UnityEngine;

namespace Game.Scripts.GamePlay.Weapons
{
    [CreateAssetMenu(fileName = "WeaponLevelData", menuName = "Weapons/WeaponLevelData")]
    public class WeaponLevelData : ScriptableObject
    {
        public int cooldown;
        public int baseMultishot;
        public SpreadType spreadType;
        public ProjectileData projectileData;
        public bool useFixedRotation;
    }
    
    public enum SpreadType
    {
        Linear,
        SideBySide,
        Cone,
        Circular,
        LinearWithSpread,
    }
}