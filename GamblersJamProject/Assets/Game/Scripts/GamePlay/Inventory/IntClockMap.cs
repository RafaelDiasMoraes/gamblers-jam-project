using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.GamePlay.Inventory
{
    [CreateAssetMenu(fileName = "IntClockMap", menuName = "OverClockd/Int Clock Map", order = 0)]
    public class IntClockMap : ScriptableObject
    {
        [SerializeField]
        private int[] _clockIntMap = new[]{1, 2, 3, 3, 4, 4, 5, 5, 6, 6, 6, 7};
        
        public int[] ClockIntMap => _clockIntMap;
    }
}