using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.GamePlay.Inventory
{
    [CreateAssetMenu(fileName = "InventoryClockMap", menuName = "OverClockd/Inventory Clock Map", order = 0)]
    public class InventoryClockMap : ScriptableObject
    {
        [SerializeField]
        private Dictionary<int, int> _itemClockToCountMap = new Dictionary<int, int>();
        
        public Dictionary<int, int> ItemClockToCountMap => _itemClockToCountMap;
    }
}