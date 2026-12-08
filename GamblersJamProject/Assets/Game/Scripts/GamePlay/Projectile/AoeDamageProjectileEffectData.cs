using UnityEngine;

namespace Game.Scripts.GamePlay.Projectile
{
    [CreateAssetMenu(fileName = "AoeDamageProjectileEffectData", menuName = "Projectiles/AoeDamageProjectileEffectData")]
    public class AoeDamageProjectileEffectData : ProjectileEffectData
    {
        public int damage;
        public float radius;
    }
}