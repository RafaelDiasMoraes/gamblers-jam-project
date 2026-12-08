using UnityEngine;

namespace Game.Scripts.GamePlay.Projectile
{
    [CreateAssetMenu(fileName = "SplitProjectileEffectData", menuName = "Projectiles/SplitProjectileEffectData")]
    public class SplitProjectileEffectData : ProjectileEffectData
    {
        public int quantity;
        public ProjectileData splitProjectile;
    }
}