using System.Collections.Generic;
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

        public IReadOnlyCollection<IItem> Weapons { get; private set; } = new List<IItem>();
        public IReadOnlyCollection<IItem> PassiveItems { get; private set; } = new List<IItem>();
        public int MaxItemCount => _maxItemCount;

#if UNITY_EDITOR
        
        private int _currentWeaponIndexCountDebug;
        private int _currentPassiveIndexCountDebug;
#endif


        private void Awake()
        {
            int value = intClockMap.ClockIntMap[GameTaskManager.Instance.CurrentMemoryClockValue];
            _maxItemCount = value;
            GameTaskManager.Instance.OnMemoryClockUpdate += HandleOnMemoryClockUpdate;
            playerInventoryUI.Initialize(intClockMap.ClockIntMap[^1]);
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
            Weapons = _weapons.Values;
            _passiveItems.Clear();
            PassiveItems = _passiveItems.Values;
        }

        public void AddWeapon(WeaponData weapon)
        {

            if (_weapons.TryGetValue(weapon.itemName, out var item))
            {
                if (!item.LevelUp(GameplayManager.Instance.GlitchedLevelUpScoreThresholdAchieved))
                {
                    return;
                }
                playerInventoryUI.UpdateWeapon(item);
                return;
            }
            if (_weapons.Count >= _maxItemCount)
            {
                return;
            }
            WeaponItem newWeapon = new (weapon, OnCooldownUpdated);
            _weapons.Add(weapon.itemName, newWeapon);
            Weapons = _weapons.Values;
            if (_maxItemCount > intClockMap.ClockIntMap[5])
            {
                GameplayManager.Instance.AddGlitchScore(_maxItemCount * 10);
            }

            UpdateUI();

            void OnCooldownUpdated(WeaponItem weaponItem)
            {
                playerInventoryUI?.UpdateWeapon(weaponItem);
            }
        }

        public void AddPassiveItem(PassiveItemData passiveItem)
        {

            if (_passiveItems.TryGetValue(passiveItem.itemName, out var item))
            {
                if (!item.LevelUp(GameplayManager.Instance.GlitchedLevelUpScoreThresholdAchieved))
                {
                    return;
                }

                
                playerInventoryUI.UpdatePassiveItem(item);
                return;
            }
            if (_passiveItems.Count >= _maxItemCount)
            {
                return;
            }
            PassiveItem newPassiveItem = new (passiveItem, _playerCharacterController);
            _passiveItems.Add(passiveItem.itemName, newPassiveItem);
            PassiveItems = _passiveItems.Values;
            newPassiveItem.ApplyEffects(_playerCharacterController);
            
            UpdateUI();
        }
        
        private void HandleOnMemoryClockUpdate(int newValue)
        {
            int value = intClockMap.ClockIntMap[newValue];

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