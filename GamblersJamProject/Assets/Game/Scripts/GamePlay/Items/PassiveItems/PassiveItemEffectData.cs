using Game.Scripts.GamePlay.Stats;
using UnityEngine;

namespace Game.Scripts.GamePlay.Items.PassiveItems
{
    [CreateAssetMenu(fileName = "PassiveItemEffectData", menuName = "Item/PassiveItemEffectData")]
    public class PassiveItemEffectData : ScriptableObject
    {
        public StatsType effectStatsType;
        public GameObject effectPrefabWhenActive;
        
    }
}