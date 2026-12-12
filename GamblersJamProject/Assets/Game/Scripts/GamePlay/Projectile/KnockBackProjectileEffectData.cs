using UnityEngine;

namespace Game.Scripts.GamePlay.Projectile
{
    [CreateAssetMenu(fileName = "KnockBackProjectileEffectData", menuName = "Projectiles/ProjectileEffects/KnockBackProjectileEffectData")]
    public class KnockBackProjectileEffectData : ProjectileEffectData
    {
        public float force;
    }
}