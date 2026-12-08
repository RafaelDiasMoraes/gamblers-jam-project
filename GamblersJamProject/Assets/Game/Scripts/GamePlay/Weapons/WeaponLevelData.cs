using Game.Scripts.GamePlay.Projectile;
using UnityEngine;

namespace Game.Scripts.GamePlay.Weapons
{
    [CreateAssetMenu(fileName = "WeaponLevelData", menuName = "Weapons/WeaponLevelData")]
    public class WeaponLevelData : ScriptableObject
    {
        public ProjectileData projectileData;
    }
}