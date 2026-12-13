using System;
using System.Collections;
using System.Collections.Generic;
using Game.Scripts.GamePlay.Enemies;
using Game.Scripts.GamePlay.TaskManager;
using Game.Scripts.UI;
using UnityEngine;
using Object = System.Object;
using Random = UnityEngine.Random;

namespace Game.Scripts.GamePlay.Managers
{
   public class EnemyWaveState
   {
      public readonly EnemyWaveData WaveData;
      public float NextTimeToSpawn;

      public EnemyWaveState(EnemyWaveData waveData)
      {
         WaveData = waveData;
      }
   }

   public class EnemiesManager : MonoBehaviour, IResetComponent
   {
      public static EnemiesManager Instance;

      [SerializeField] private Collider spawnAreaCollider;
      [SerializeField] private Transform enemiesParent;

      [SerializeField] private DamageNumbersUI damageNumbersUI;
      [SerializeField] private GameWavesData[] gameWavesPool;
      [SerializeField] private float enemySpawnDistance = 30;
      [SerializeField] private float bossSpawnDistance = 40;
      
      private readonly List<EnemyWaveState> enemyWaves = new();
      private Dictionary<EnemyWaveState, Stack<EnemyCharacterController>> enemiesPool = new();
      private PlayerCharacterController playerCharacterController;

      private bool _bossSpawned;
      private bool _glitchedBossSpawned;

      public Dictionary<EnemyWaveState, Stack<EnemyCharacterController>> EnemiesPool => enemiesPool;

      public void Awake()
      {
         Instance = this;
      }

      public void Initialize()
      {
         playerCharacterController = FindAnyObjectByType<PlayerCharacterController>();

         int gameWavesId = Random.Range(0, gameWavesPool.Length);
         enemyWaves.Clear();
         var pickedGamePool = gameWavesPool[gameWavesId];
         foreach (var enemyWaveData in pickedGamePool.waves)
         {
            enemyWaves.Add(new EnemyWaveState(enemyWaveData));
         }
         
         for (int i = 0; i < enemyWaves.Count; i++)
         {
            var characterControllers = new Stack<EnemyCharacterController>();
            for (int j = 0; j < enemyWaves[i].WaveData.poolSize; j++)
            {
               var enemyCharacterController = Instantiate(enemyWaves[i].WaveData.enemyCharacterController, enemiesParent);
               enemyCharacterController.Initialize(enemyWaves[i], playerCharacterController, damageNumbersUI);
            
               characterControllers.Push(enemyCharacterController);
            }
            enemiesPool.Add(enemyWaves[i], characterControllers);
         }

         _bossSpawned = false;
         _glitchedBossSpawned = false;

         StartCoroutine(SpawnEnemiesRoutine());
      }
      
      public void ResetComponent()
      {

         foreach (Transform child in enemiesParent)
         {
            Destroy(child.gameObject);
         }
         Initialize();
      }

      public IEnumerator SpawnEnemiesRoutine()
      {
         while (true)
         {
            SpawnEnemies();
            yield return new WaitForSeconds(1);
         }
      }

      public void SpawnEnemies()
      {
         foreach (var enemyWave in enemyWaves)
         {
            if ((enemyWave.WaveData.isGlitchedBossWave || enemyWave.WaveData.isBossWave) && 
                !_glitchedBossSpawned && !_bossSpawned && GameplayManager.Instance.BossStage)
            {
               if (enemyWave.WaveData.isBossWave && GameplayManager.Instance.GlitchedBossStage)
               {
                  continue;
               }
               EnemyCharacterController bossCharacterController = SpawnEnemy(enemyWave);
               if (bossCharacterController != null)
               {
                  bossCharacterController.OnDie += OnBossDie;
               }
               _bossSpawned = true;
               _glitchedBossSpawned = true;
            }
            
            if (!enemyWave.WaveData.isBossWave && !enemyWave.WaveData.isGlitchedBossWave &&
                (!_bossSpawned && !_glitchedBossSpawned && GameplayManager.Instance.Stage >= enemyWave.WaveData.stageToSpawn) ||
                ((_bossSpawned || _glitchedBossSpawned) && enemyWave.WaveData.canSpawnDuringBoss))
            {
               float overclockTimeModifier = GameTaskManager.Instance.CurrentCPUClockValue > 5
                  ? GameTaskManager.Instance.CurrentCpuSpeedCoefficient
                  : 1f;
               enemyWave.NextTimeToSpawn += overclockTimeModifier;
               if (enemyWave.NextTimeToSpawn >= enemyWave.WaveData.delayToSpawn)
               {
                  enemyWave.NextTimeToSpawn = 0;
         
                  for (int i = 0; i < enemyWave.WaveData.spawnSize; i++)
                  {
                     if (Random.Range(0, 100) <= enemyWave.WaveData.spawnChance)
                     {
                        SpawnEnemy(enemyWave);
                     }
                  }
               }
            }
         }
      }

      private void OnBossDie(EnemyCharacterController characterController)
      {
         GameplayManager.Instance.OnPlayerWin();
         characterController.OnDie -= OnBossDie;
      }

      public void DisableEnemy(EnemyWaveState enemyWaveState, EnemyCharacterController enemyCharacterController)
      {
         
         enemyCharacterController.gameObject.SetActive(false);
         enemiesPool[enemyWaveState].Push(enemyCharacterController);
      }
      
      public EnemyCharacterController SpawnEnemy(EnemyWaveState enemyWaveState)
      {
         var stack = enemiesPool[enemyWaveState];
         if (stack.Count > 0)
         {
            var enemyCharacterController = stack.Pop();
            float spawnDistance;
            if (enemyWaveState.WaveData.isGlitchedBossWave)
            {
               spawnDistance = enemySpawnDistance;
            }
            else if (enemyWaveState.WaveData.isBossWave)
            {
               spawnDistance = bossSpawnDistance;
            }
            else
            {
               spawnDistance = bossSpawnDistance * 1.5f;
            }
            enemyCharacterController.Spawn(GetRandomSpawnPoint(spawnDistance));
            return enemyCharacterController;
         }
         return null;
      }

      private Vector3 GetRandomSpawnPoint(float spawnDistance)
      {
         var circlePoints = GetCirclePoints(playerCharacterController.transform.position,
            spawnDistance,
            36);

         Vector3 spawnPoint;
         do
         {
            var index = Random.Range(0, circlePoints.Count);
            spawnPoint = circlePoints[index];
            circlePoints.RemoveAt(index);
            
         } while (!IsValidSpawnPoint(spawnPoint) && circlePoints.Count > 0);
         
         return spawnPoint;
      }

      private bool IsValidSpawnPoint(Vector3 point)
      {
         return !IsInsideObstacle(point) && IsInsideSpawnArea(point);
      }

      private bool IsInsideObstacle(Vector3 point)
      {
         return Physics.SphereCast(point, 0.5f, Vector3.zero, out _);
      }

      private bool IsInsideSpawnArea(Vector3 point)
      {
         return spawnAreaCollider.bounds.Contains(point);
      }
   
      public static List<Vector3> GetCirclePoints(Vector3 point, float radius, int segments = 36)
      {
         var points = new List<Vector3>(segments);
         double angleStep = 2 * Math.PI / segments;

         for (int i = 0; i < segments; i++)
         {
            double angle = i * angleStep;
            float x = point.x + (float)(radius * Math.Cos(angle));
            float z = point.z + (float)(radius * Math.Sin(angle));
        
            points.Add(new Vector3(x, 1, z));
         }

         return points;
      }
   }
}