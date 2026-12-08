using UnityEngine;

namespace Game.Scripts.GamePlay.Projectile
{
    [CreateAssetMenu(fileName = "DealDamageProjectileEffectData", menuName = "Projectiles/DealDamageProjectileEffectData")]
    public class DealDamageProjectileEffectData : ProjectileEffectData
    {
        public float damage;
    }
}