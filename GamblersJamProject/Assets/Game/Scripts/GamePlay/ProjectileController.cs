using System;
using Game.Scripts.GamePlay.Projectile;
using UnityEngine;

namespace Game.Scripts.GamePlay
{
    public class ProjectileController : MonoBehaviour
    {
        private const int ProjectileMaxSimultaneousCollision = 5;
        
        [SerializeField] private Collider collider;
        
        private ProjectileData _projectileData;
        private Vector3 _trajectory;
        private readonly Collider[] _hitColliders = new Collider[ProjectileMaxSimultaneousCollision];
        
        private void Update()
        {
            transform.position += _trajectory;

            var collisions = Physics.OverlapSphereNonAlloc(transform.position, 0.5f, _hitColliders);
            if (collisions > 0)
            {
                for (int i = 0; i < collisions; i++)
                {
                    var hitCollider = _hitColliders[i];
                    if (!hitCollider.CompareTag("Player"))
                    {
                        OnHit(hitCollider.gameObject);
                    }
                }
            }
        }

        public void InitializeProjectile(Vector3 direction, ProjectileData projectileData)
        {
            _projectileData = projectileData;
            _trajectory = direction * projectileData.speed * Time.deltaTime;
        }

        public void OnHit(GameObject hitObject)
        {
            Debug.Log("Hit");
            foreach (var effect in _projectileData.projectileEffects)
            {
                switch (effect)
                {
                    case DealDamageProjectileEffectData dealDamageEffect:
                    {
                        var healthComponent = hitObject.GetComponent<CharacterHealth>();
                        if (!healthComponent)
                        {
                            continue;
                        }
                        healthComponent.TakeDamage((int)dealDamageEffect.damage);
                        Debug.Log($"Hit for {dealDamageEffect.damage} damage");
                        break;
                    }
                }
            }
        }
    }
}