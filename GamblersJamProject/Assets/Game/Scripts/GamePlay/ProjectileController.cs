using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Core;
using Game.Scripts.GamePlay.Damage;
using Game.Scripts.GamePlay.Projectile;
using Game.Scripts.GamePlay.TaskManager;
using Game.Scripts.GamePlay.Weapons;
using UnityEngine;

namespace Game.Scripts.GamePlay
{
    public class ProjectileController : MonoBehaviour, IResetComponent
    {
        private const int ProjectileMaxSimultaneousCollision = 5;
        private const int ProjectileAoeMaxSimultaneousCollision = 24;
        
        private const string PlayerTag = "Player";
        private const string EnemyTag = "Enemy";
        
        private ProjectileData _projectileData;
        private CharacterStats _characterStats;
        private bool _isEnemyProjectile;
        private Vector3 _trajectory;
        private int _remainingCollisions;
        private int _currentRicochetIndex;
        
        private readonly Collider[] _hitColliders = new Collider[ProjectileMaxSimultaneousCollision];
        private readonly Collider[] _aoeHitColliders = new Collider[ProjectileAoeMaxSimultaneousCollision];
        private readonly Collider[] _ricochetColliders = new Collider[ProjectileMaxSimultaneousCollision];

        private const float SameTargetHitProtectionTimeSeconds = 0.2f;
        private readonly Dictionary<string, float> _collisionIgnoreList = new();

        private float _fakeUpdateDelayTime;
        private float _slowCpuSpeedUpdateModifier = 1f;
        private float _cpuSpeedProjectileSpeedModifier = 1f;

        private void Start()
        {
            GameTaskManager.Instance.OnCPUClockUpdate += OnCpuClockUpdate;
        }

        public void ResetComponent()
        {
            Destroy(gameObject);
        }
        
        private void OnDestroy()
        {
            GameTaskManager.Instance.OnCPUClockUpdate -= OnCpuClockUpdate;
        }

        private void Update()
        {
            if (GameplayManager.Instance.IsPaused)
            {
                return;
            }
      
            if (GameTaskManager.Instance.CurrentCPUClockValue < 5)
            {
                _fakeUpdateDelayTime -= Time.deltaTime;
                if (_fakeUpdateDelayTime > 0)
                {
                    return;
                }
                _fakeUpdateDelayTime = _slowCpuSpeedUpdateModifier;
            }
            transform.position += Time.deltaTime * _cpuSpeedProjectileSpeedModifier * _trajectory;

            int collisions = Physics.OverlapSphereNonAlloc(transform.position, transform.localScale.x, _hitColliders);
            if (collisions <= 0) return;
            for (int i = 0; i < collisions; i++)
            {
                var hitCollider = _hitColliders[i];
                if (!hitCollider.isTrigger && hitCollider.enabled && !hitCollider.CompareTag(_isEnemyProjectile ? EnemyTag : PlayerTag))
                {
                    OnHit(hitCollider.gameObject);
                }
            }
        }

        public void InitializeProjectile(Vector3 direction, ProjectileData projectileData, bool isEnemyProjectile, CharacterStats characterStats)
        {
            transform.position = new Vector3(transform.position.x, 1.5f, transform.position.z);
            _projectileData = projectileData;
            _characterStats = characterStats;
            _isEnemyProjectile = isEnemyProjectile;
            _remainingCollisions = projectileData.pierceValue;
            _trajectory = direction * projectileData.speed;
            OnCpuClockUpdate(GameTaskManager.Instance.CurrentCPUClockValue);
            ProjectileAutoDestroyTask(projectileData.duration, destroyCancellationToken).Forget();
        }

        public void AddIgnoreCollision(string objectId, float timeSeconds = float.MaxValue)
        {
            _collisionIgnoreList.Add(objectId, timeSeconds);
        }

        private async UniTaskVoid ProjectileAutoDestroyTask(float duration, CancellationToken token)
        {
            Vector3 startPosition = transform.position;
            try
            {
                if (duration <= 0)
                {
                    duration = 10f;
                }

                while (duration > 0)
                {
                    if (GameplayManager.Instance.IsPaused)
                    {
                        await UniTask.Yield();
                        continue;
                    }
                    token.ThrowIfCancellationRequested();
                    if (gameObject == null || Vector3.Distance(transform.position, startPosition) > 50f)
                    {
                        break;
                    }
                    duration -= Time.unscaledDeltaTime;
                    await UniTask.Yield();
                    token.ThrowIfCancellationRequested();
                }

                if (gameObject == null)
                {
                    return;
                }
                if (_projectileData.triggerOnHitOnDurationEnd)
                {
                    OnHit(gameObject);
                }
                Destroy(gameObject);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        private void OnHit(GameObject hitObject)
        {
            string hitObjectId = hitObject.GetEntityId().ToString();
            
            if (!_collisionIgnoreList.TryAdd(hitObjectId, Time.time))
            {
                if (Time.time - _collisionIgnoreList[hitObjectId] < SameTargetHitProtectionTimeSeconds)
                {
                    return;
                }
                _collisionIgnoreList[hitObjectId] = Time.time;
            }
            
            Instantiate(_projectileData.onHitVfxPrefab, hitObject.transform.position, Quaternion.identity);
            if (!_isEnemyProjectile)
            {
                SoundManager.Instance.PlayProjectileHitSound(hitObject.transform, _projectileData);
            }
            
            foreach (var effect in _projectileData.projectileEffects)
            {
                switch (effect)
                {
                    case DealDamageProjectileEffectData dealDamageEffect:
                    {
                        var healthComponent = hitObject.GetComponent<CharacterStats>();
                        if (!healthComponent)
                        {
                            continue;
                        }
                        
                        DamageResult damageResult = new() { TotalDamage = dealDamageEffect.damage, CritTier = 0 };
                        if (_characterStats)
                        {
                            damageResult = _characterStats.CalculateDamage(damageResult.TotalDamage);
                        }
                        healthComponent.TakeDamage(damageResult);
                        break;
                    }
                    case AoeDamageProjectileEffectData aoeDamage:
                    {
                        int aoeTargets =
                            Physics.OverlapSphereNonAlloc(transform.position, aoeDamage.radius, _aoeHitColliders);
                        for (int i = 0; i < aoeTargets; i++)
                        {
                            var aoeHitCollider = _aoeHitColliders[i];
                            if (aoeHitCollider.CompareTag(_isEnemyProjectile ? PlayerTag : EnemyTag))
                            {
                                var healthComponent = aoeHitCollider.GetComponent<CharacterStats>();
                                if (!healthComponent)
                                {
                                    continue;
                                }
                                DamageResult damageResult = new() { TotalDamage = aoeDamage.damage, CritTier = 0 };
                                if (_characterStats)
                                {
                                    damageResult = _characterStats.CalculateDamage(damageResult.TotalDamage);
                                }
                                healthComponent.TakeDamage(damageResult);
                            }
                        }
                        break;
                    }
                    case RicochetProjectileEffectData ricochet:
                    {
                        if (ricochet.bounces <= _currentRicochetIndex)
                        {
                            break;
                        }

                        _currentRicochetIndex++;
                        int ricochetTargets =
                            Physics.OverlapSphereNonAlloc(transform.position, ricochet.range, _ricochetColliders);
                        if (ricochetTargets <= 0) break;
                        for (int i = 0; i < ricochetTargets; i++)
                        {
                            var ricochetCollider = _ricochetColliders[i];
                            if (ricochetCollider.CompareTag(_isEnemyProjectile ? PlayerTag : EnemyTag))
                            {
                                var ricochetDirection = (ricochetCollider.transform.position - transform.position)
                                    .normalized.ToXZPlane();
                                InitializeProjectile(ricochetDirection, _projectileData, _isEnemyProjectile, _characterStats);
                                _remainingCollisions++;
                                break;
                            }
                        }
                        break;
                    }
                    case KnockBackProjectileEffectData knockBack:
                        
                        var enemyCharacterController = hitObject.GetComponent<EnemyCharacterController>();
                        if (!enemyCharacterController || enemyCharacterController.isBossEnemy || enemyCharacterController.isGlitchedBossEnemy)
                        {
                            continue;
                        }
                        
                        enemyCharacterController.ApplyForce(knockBack.force * (hitObject.transform.position - transform.position).normalized);
                        
                        break;
                    case SplitProjectileEffectData splitEffect:
                    {
                        var splitDirection = -_trajectory.normalized.ToXZPlane();
                        var splitSpreadData = ProjectileUtility.CalculateProjectileSpread(SpreadType.Circular,
                            splitEffect.quantity, transform.position, splitDirection);
                        foreach (var (originPoint, targetDirection) in splitSpreadData)
                        {
                            var newProjectile = Instantiate(splitEffect.splitProjectile.projectilePrefab, originPoint,
                                Quaternion.FromToRotation(Vector3.forward, targetDirection));
                            newProjectile.InitializeProjectile(targetDirection, splitEffect.splitProjectile,
                                _isEnemyProjectile, _characterStats);
                            newProjectile.AddIgnoreCollision(hitObject.GetEntityId().ToString());
                        }
                        break;
                    }
                }
            }

            if (_remainingCollisions-- == 0)
            {
                Destroy(gameObject);
            }
        }

        private void OnCpuClockUpdate(int value)
        {
            if (value < 5)
            {
                _slowCpuSpeedUpdateModifier = GameTaskManager.Instance.CurrentCpuSpeedFrameTime;
                _cpuSpeedProjectileSpeedModifier = GameTaskManager.Instance.CurrentCpuSpeedCoefficient / 2;
            }
            else
            {
                _slowCpuSpeedUpdateModifier = 1;
                _cpuSpeedProjectileSpeedModifier = GameTaskManager.Instance.CurrentCpuSpeedCoefficient;
            }
        }
    }
}