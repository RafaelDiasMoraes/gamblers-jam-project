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
        
        private readonly Dictionary<string, IItem> _weapons = new ();
        private readonly Dictionary<string, IItem> _passiveItems = new ();
        private int _maxItemCount;
        private PlayerCharacterController _playerCharacterController;
        
        public IReadOnlyCollection<IItem> Weapons => _weapons.Values;
        public IReadOnlyCollection<IItem> PassiveItems => _passiveItems.Values;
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
            playerInventoryUI.PopulateWeapons(Weapons, _maxItemCount);
            playerInventoryUI.PopulatePassiveItems(PassiveItems, _maxItemCount);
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
            _weapons.Clear();
            _passiveItems.Clear();
        }

        public void AddWeapon(WeaponData weapon)
        {
            if (_weapons.Count >= _maxItemCount)
            {
                return;
            }

            if (_weapons.TryGetValue(weapon.itemName, out var item))
            {
                item.LevelUp();
            }
            else
            {
                var newWeapon = new WeaponItem(weapon);
                _weapons.Add(weapon.itemName, newWeapon);
            }
            UpdateUI();
        }

        public void AddPassiveItem(PassiveItemData passiveItem)
        {
            if (_passiveItems.Count >= _maxItemCount)
            {
                return;
            }

            if (_passiveItems.TryGetValue(passiveItem.itemName, out var item))
            {
                item.LevelUp();
            }
            else
            {
                PassiveItem newPassiveItem = new (passiveItem, _playerCharacterController);
                _passiveItems.Add(passiveItem.itemName, newPassiveItem);
                newPassiveItem.ApplyEffects(_playerCharacterController);
            }
            
            UpdateUI();
        }
        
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
            playerInventoryUI.PopulateWeapons(Weapons, _maxItemCount);
            playerInventoryUI.PopulatePassiveItems(PassiveItems, _maxItemCount);
        }
        
    }
}