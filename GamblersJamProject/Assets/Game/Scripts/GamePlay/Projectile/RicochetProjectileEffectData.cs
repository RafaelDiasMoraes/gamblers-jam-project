using UnityEngine;

namespace Game.Scripts.GamePlay.Projectile
{
    [CreateAssetMenu(fileName = "RicochetProjectileEffectData", menuName = "Projectiles/RicochetProjectileEffectData")]
    public class RicochetProjectileEffectData : ProjectileEffectData
    {
        public int bounces;
        public float range;
    }
}