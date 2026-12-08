using UnityEngine;

namespace Game.Scripts.GamePlay.Projectile
{
    public abstract class ProjectileEffectData : ScriptableObject { }

    [CreateAssetMenu(fileName = "DealDamageProjectileEffectData", menuName = "Projectiles/DealDamageProjectileEffectData")]
    public class DealDamageProjectileEffectData : ProjectileEffectData
    {
        public float damage;
    }

    [CreateAssetMenu(fileName = "RicochetProjectileEffectData", menuName = "Projectiles/RicochetProjectileEffectData")]
    public class RicochetProjectileEffectData : ProjectileEffectData
    {
        public int bounces;
    }

    [CreateAssetMenu(fileName = "SplitProjectileEffectData", menuName = "Projectiles/SplitProjectileEffectData")]
    public class SplitProjectileEffectData : ProjectileEffectData
    {
        public int quantity;
    }
}