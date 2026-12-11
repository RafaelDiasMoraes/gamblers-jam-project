using UnityEngine;

namespace Game.Scripts.GamePlay.Projectile
{
    [CreateAssetMenu(fileName = "DealDamageProjectileEffectData", menuName = "Projectiles/ProjectileEffects/DealDamageProjectileEffectData")]
    public class DealDamageProjectileEffectData : ProjectileEffectData
    {
        public float damage;
    }
}