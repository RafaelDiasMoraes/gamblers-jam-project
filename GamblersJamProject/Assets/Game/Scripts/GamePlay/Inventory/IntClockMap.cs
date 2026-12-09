using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.GamePlay.Inventory
{
    [CreateAssetMenu(fileName = "IntClockMap", menuName = "OverClockd/Int Clock Map", order = 0)]
    public class IntClockMap : ScriptableObject
    {
        [SerializeField]
        private Dictionary<int, int> _clockIntMap = new Dictionary<int, int>{{0, 0}, {1, 0}, {2, 0}, {3, 0}, {4, 0}, {5, 0}, {6, 0}, {7, 0}, {8, 0}, {9, 0}, {10, 0}, {11, 0}};
        
        public Dictionary<int, int> ClockIntMap => _clockIntMap;
    }
}