using UnityEngine;

namespace Game.Scripts.GamePlay.Enemies
{
    [CreateAssetMenu(fileName = "GameWavesData", menuName = "Enemy/Game Waves Data")]
    public class GameWavesData : ScriptableObject
    {
        public EnemyWaveData[] waves;
    }
}