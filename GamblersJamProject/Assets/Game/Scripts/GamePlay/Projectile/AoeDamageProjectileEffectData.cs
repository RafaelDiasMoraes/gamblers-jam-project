using UnityEngine;

namespace Game.Scripts.GamePlay.Projectile
{
    [CreateAssetMenu(fileName = "AoeDamageProjectileEffectData", menuName = "Projectiles/AoeDamageProjectileEffectData")]
    public class AoeDamageProjectileEffectData : ProjectileEffectData
    {
        public float damage;
        public float radius;
    }
}