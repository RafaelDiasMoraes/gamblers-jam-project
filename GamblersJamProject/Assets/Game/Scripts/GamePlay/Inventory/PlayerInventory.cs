using System;
using System.Collections.Generic;
using Game.Scripts.GamePlay.TaskManager;
using Mono.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.GamePlay.Inventory
{
    public class PlayerInventory : MonoBehaviour
    {
        [SerializeField]
        private PlayerInventoryUI playerInventoryUI;
        [SerializeField]
        private InventoryClockMap inventoryClockMap;
        
        private readonly List<IItem> _weapons = new ();
        private readonly List<IItem> _passiveItems = new ();
        private int _maxItemCount;
        
        public IReadOnlyCollection<IItem> Weapons => _weapons.AsReadOnly();
        public IReadOnlyCollection<IItem> PassiveItems => _passiveItems.AsReadOnly();

        private void Awake()
        {
            if (!inventoryClockMap.ItemClockToCountMap.TryGetValue(GameTaskManager.Instance.CurrentMemoryClockValue, out int value))
            {
                throw new ArgumentOutOfRangeException("Inventory Clock Value: " + GameTaskManager.Instance.CurrentMemoryClockValue);
            }
            _maxItemCount = value;
        }
    }
}