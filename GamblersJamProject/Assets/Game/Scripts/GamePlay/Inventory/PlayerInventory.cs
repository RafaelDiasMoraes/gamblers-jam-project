using System;
using System.Collections.Generic;
using System.Linq;
using Game.Scripts.GamePlay.Items.PassiveItems;
using Game.Scripts.GamePlay.TaskManager;
using Game.Scripts.GamePlay.Weapons;
using UnityEngine;

namespace Game.Scripts.GamePlay.Inventory
{
    public class PlayerInventory : MonoBehaviour
    {
        [SerializeField]
        private PlayerInventoryUI playerInventoryUI;
        [SerializeField]
        private IntClockMap intClockMap;
        
        private readonly List<IItem> _weapons = new ();
        private readonly List<IItem> _passiveItems = new ();
        private int _maxItemCount;
        private PlayerCharacterController _playerCharacterController;
        
        public IReadOnlyCollection<IItem> Weapons => _weapons.AsReadOnly();
        public IReadOnlyCollection<IItem> PassiveItems => _passiveItems.AsReadOnly();
        public int MaxItemCount => _maxItemCount;

#if UNITY_EDITOR
        
        private int _currentWeaponIndexCountDebug;
        private int _currentPassiveIndexCountDebug;
#endif


        private void Awake()
        {
            if (!intClockMap.ClockIntMap.TryGetValue(GameTaskManager.Instance.CurrentMemoryClockValue, out int value))
            {
                throw new ArgumentOutOfRangeException("Inventory Clock Value: " + GameTaskManager.Instance.CurrentMemoryClockValue);
            }
            _maxItemCount = value;
            GameTaskManager.Instance.OnMemoryClockUpdate += HandleOnMemoryClockUpdate;
            playerInventoryUI.Initialize(intClockMap.ClockIntMap.Values.ToList()[^1]);
            playerInventoryUI.PopulateWeapons(_weapons, _maxItemCount);
            playerInventoryUI.PopulatePassiveItems(_passiveItems, _maxItemCount);
        }

        private void OnDestroy()
        {
            GameTaskManager.Instance.OnMemoryClockUpdate -= HandleOnMemoryClockUpdate;
        }

        public void Initialize(PlayerCharacterController playerCharacterController)
        {
            _playerCharacterController = playerCharacterController;
            Reset();
        }

        public void Reset()
        {
            for (int i = _weapons.Count - 1; i >= 0; i--)
            {
                _weapons.RemoveAt(i);
                
            }

            for (int i = _passiveItems.Count - 1; i >= 0; i--)
            {
                _passiveItems.RemoveAt(i);
            }
  
        }

        public void AddWeapon(WeaponData weapon)
        {
            if (_weapons.Count >= _maxItemCount)
            {
                return;
            }

            var newWeapon = new WeaponItem(weapon);
            _weapons.Add(newWeapon);
            UpdateUI();
        }

        public void AddPassiveItem(PassiveItemData passiveItem)
        {
            if (_passiveItems.Count >= _maxItemCount)
            {
                return;
            }
            PassiveItem newPassiveItem = new (passiveItem, _playerCharacterController);
            _passiveItems.Add(newPassiveItem);
            newPassiveItem.ApplyEffects(_playerCharacterController);
            UpdateUI();
        }

        public void LevelUpItem(IItem item)
        {
            if (item is WeaponItem)
            {
                _weapons.Find(x => x == item)?.LevelUp();
                return;
            }

            if (item is PassiveItem)
            {
                _passiveItems.Find(x => x == item)?.LevelUp();
            }
        }
#if UNITY_EDITOR
        [ContextMenu("Level Up Weapon")]
        public void LevelUpWeaponDebug()
        {
            if (_currentWeaponIndexCountDebug >= _weapons.Count)
            {
                _currentPassiveIndexCountDebug = 0;
                return;
            }
            IItem weapon = _weapons[_currentPassiveIndexCountDebug++];
            Debug.Log($"Level Up Weapon {weapon} to {weapon.CurrentLevel + 1}");
            LevelUpItem(weapon);
            if (_currentWeaponIndexCountDebug >= _weapons.Count)
            {
                _currentPassiveIndexCountDebug = 0;
            }
        }
        [ContextMenu("Level Up Passive Item")]
        public void LevelUpPassiveItemDebug()
        {
            if (_currentPassiveIndexCountDebug >= _weapons.Count)
            {
                _currentPassiveIndexCountDebug = 0;
                return;
            }
            IItem passiveItem = _passiveItems[_currentPassiveIndexCountDebug++];
            Debug.Log($"Level Up Passive Item {passiveItem.Name} to {passiveItem.CurrentLevel + 1}");
            LevelUpItem(passiveItem);
            if (_currentWeaponIndexCountDebug >= _weapons.Count)
            {
                _currentPassiveIndexCountDebug = 0;
            }
        }
        #endif
        
        private void HandleOnMemoryClockUpdate(int newValue)
        {
            if (!intClockMap.ClockIntMap.TryGetValue(GameTaskManager.Instance.CurrentMemoryClockValue, out int value))
            {
                throw new ArgumentOutOfRangeException("Inventory Clock Value: " + GameTaskManager.Instance.CurrentMemoryClockValue);
            }

            if (_maxItemCount == value)
            {
                return;
            }
            _maxItemCount = value;
            UpdateUI();

        }

        private void UpdateUI()
        {
            playerInventoryUI.PopulateWeapons(_weapons, _maxItemCount);
            playerInventoryUI.PopulatePassiveItems(_passiveItems, _maxItemCount);
        }
        
    }
}