using System;
using System.Collections;
using System.Collections.Generic;
using Game.Scripts.UI;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

[Serializable]
public class EnemyTemplate
{
   public EnemyCharacterController enemyCharacterController;
   public int spawnChange;
   public int poolSize;
   public int spawnSize;
   public int delayToSpawn;

   public int stageToSpawn;
   
   [NonSerialized]
   public float nextTimeToSpawn;
}
public class EnemiesManager : MonoBehaviour
{
   public static EnemiesManager Instance;

   [SerializeField] private DamageNumbersUI damageNumbersUI;

   [SerializeField]
   private List<EnemyTemplate> enemiesTemplate = new List<EnemyTemplate>();

   [SerializeField] 
   private float spawnDistance = 30;
   
   private Dictionary<EnemyTemplate, Stack<EnemyCharacterController>> enemiesPool =
      new Dictionary<EnemyTemplate, Stack<EnemyCharacterController>>();

   private PlayerCharacterController playerCharacterController;


   public void Awake()
   {
      Instance = this;
   }

   public void Start()
   {
      InitializeEnemies();
   }

   public void InitializeEnemies()
   {
      playerCharacterController = FindAnyObjectByType<PlayerCharacterController>();
      
      for (int i = 0; i < enemiesTemplate.Count; i++)
      {
         var characterControllers = new Stack<EnemyCharacterController>();
         for (int j = 0; j < enemiesTemplate[i].poolSize; j++)
         {
            var enemyCharacterController = Instantiate(enemiesTemplate[i].enemyCharacterController);
            enemyCharacterController.Initialize(enemiesTemplate[i], playerCharacterController, damageNumbersUI);
            
            characterControllers.Push(enemyCharacterController);
         }
         
         enemiesPool.Add(enemiesTemplate[i], characterControllers);
      }

      StartCoroutine(SpawnEnemiesRoutine());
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
      foreach (var enemyTemplate in enemiesTemplate)
      {
         var spawnChance = Random.Range(0, 100);
         
         if (enemyTemplate.spawnChange >= spawnChance && enemyTemplate.nextTimeToSpawn <= Time.time && GameplayManager.Instance.Stage >= enemyTemplate.stageToSpawn)
         {
            enemyTemplate.nextTimeToSpawn = Time.time + enemyTemplate.delayToSpawn;
         
            for (int i = 0; i < enemyTemplate.spawnSize; i++)
            {
               SpawnEnemy(enemyTemplate);
            }
         }
      }
   }

   public void DisableEnemy(EnemyTemplate enemyTemplate, EnemyCharacterController enemyCharacterController)
   {
      enemyCharacterController.gameObject.SetActive(false);
      enemiesPool[enemyTemplate].Push(enemyCharacterController);
   }
   public void SpawnEnemy(EnemyTemplate enemyTemplate)
   {
      var stack = enemiesPool[enemyTemplate];
      if (stack.Count > 0)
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
            
         } while (!IsInsideMap(spawnPoint) && circlePoints.Count > 0);

         var enemyCharacterController = stack.Pop();
         
         enemyCharacterController.Spawn( spawnPoint);
      }
   }

   public bool IsInsideMap(Vector3 point)
   {
      RaycastHit hit;
      return Physics.SphereCast(point, 0.1f, Vector3.zero, out hit, 0);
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
        
         points.Add(new Vector3(x, point.y, z));
      }

      return points;
   }
}
