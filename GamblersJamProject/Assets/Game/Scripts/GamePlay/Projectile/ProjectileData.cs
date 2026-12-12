using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.GamePlay.Projectile
{
    [CreateAssetMenu(fileName = "ProjectileData", menuName = "Projectiles/ProjectileData")]
    public class ProjectileData : ScriptableObject
    {
        public float speed;
        public int pierceValue;
        public float duration;
        public bool triggerOnHitOnDurationEnd;
        public List<ProjectileEffectData> projectileEffects;
        public ProjectileController projectilePrefab;
        public GameObject onHitVfxPrefab;
        public AudioClip onHitSfx;
    }
}