using UnityEngine;

namespace Game.Scripts.GamePlay.Enemies
{
    [CreateAssetMenu(fileName = "EnemyWaveData", menuName = "Enemy/Enemy Wave Data")]
    public class EnemyWaveData : ScriptableObject
    {
        public EnemyCharacterController enemyCharacterController;
        public int spawnChance;
        public int poolSize;
        public int spawnSize;
        public int delayToSpawn;
        public int stageToSpawn;
        public bool isBossWave;
        public bool isGlitchedBossWave;
        public bool canSpawnDuringBoss;
    }
}