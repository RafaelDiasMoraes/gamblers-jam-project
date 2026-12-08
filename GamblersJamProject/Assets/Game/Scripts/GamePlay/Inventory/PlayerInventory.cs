using System;
using System.Collections.Generic;
using System.Linq;
using Game.Scripts.GamePlay.TaskManager;
using Game.Scripts.GamePlay.Weapons;
using Mono.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.GamePlay.Inventory
{
    public class PlayerInventory : MonoBehaviour
    {
        [SerializeField] private InputActionReference addItemInputReference;
        [SerializeField] private InputActionReference removeItemInputReference;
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
            GameTaskManager.Instance.OnMemoryClockUpdate += HandleOnMemoryClockUpdate;
            addItemInputReference.action.performed += HandleOnAddItem;
            removeItemInputReference.action.performed += HandleOnRemoveItem;
            playerInventoryUI.Initialize(inventoryClockMap.ItemClockToCountMap.Values.ToList()[^1]);
            playerInventoryUI.PopulateWeapons(_weapons, _maxItemCount);
            playerInventoryUI.PopulatePassiveItems(_passiveItems, _maxItemCount);
        }

        private void OnDestroy()
        {
            GameTaskManager.Instance.OnMemoryClockUpdate -= HandleOnMemoryClockUpdate;
            addItemInputReference.action.performed -= HandleOnAddItem;
            removeItemInputReference.action.performed -= HandleOnRemoveItem;
        }

        public void AddWeapon(WeaponData weapon)
        {
            if (_weapons.Count >= _maxItemCount)
            {
                return;
            }
            _weapons.Add(weapon);
            UpdateUI();
        }

        private void HandleOnAddItem(InputAction.CallbackContext callbackContext)
        {
            if (_weapons.Count >= _maxItemCount)
            {
                return;
            }
            List<IItem> mockWeapons = MockWeapons();
            IItem randomWeapon = mockWeapons[UnityEngine.Random.Range(0, mockWeapons.Count)];
            _weapons.Add(randomWeapon);
            
            List<IItem> mockPassiveItems = MockPassiveItems();
            IItem randomItem = mockPassiveItems[UnityEngine.Random.Range(0, mockPassiveItems.Count)];
            _passiveItems.Add(randomItem);
            UpdateUI();
        }
        
        private void HandleOnRemoveItem(InputAction.CallbackContext obj)
        {
            if (_weapons.Count == 0)
            {
                return;
                
            }
            _weapons.RemoveAt(_weapons.Count - 1);
            _passiveItems.RemoveAt(_passiveItems.Count - 1);
            UpdateUI();
        }

        private void HandleOnMemoryClockUpdate(int newValue)
        {
            if (!inventoryClockMap.ItemClockToCountMap.TryGetValue(GameTaskManager.Instance.CurrentMemoryClockValue, out int value))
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
        
        

        private static List<IItem> MockWeapons()
        {
            List<IItem> mockWeapons = new()
            {
                new MockItem("Temp/InventoryIcons/weapon_axe", "Weapon Axe"),
                new MockItem("Temp/InventoryIcons/weapon_axe_2", "Weapon Axe 2"),
                new MockItem("Temp/InventoryIcons/weapon_axe_green", "Weapon Axe Green"),
                new MockItem("Temp/InventoryIcons/weapon_eye_orb", "Weapon Eye Orb"),
                new MockItem("Temp/InventoryIcons/weapon_magical_fish", "Weapon Magical Fish"),
                new MockItem("Temp/InventoryIcons/weapon_venom_fangs", "Weapon Venom Fangs")
            };
            return mockWeapons;
        }
        
        private static List<IItem> MockPassiveItems()
        {
            List<IItem> mockWeapons = new()
            {
                new MockItem("Temp/InventoryIcons/item_bracelet", "Item Bracelet"),
                new MockItem("Temp/InventoryIcons/item_crystal", "Item Crystal"),
                new MockItem("Temp/InventoryIcons/item_dragon_tooth", "Item Dragon Tooth"),
                new MockItem("Temp/InventoryIcons/item_hard_tooth", "Item Hard Tooth"),
                new MockItem("Temp/InventoryIcons/item_leaf", "Item Leaf"),
                new MockItem("Temp/InventoryIcons/item_red_gem", "Item Red Gem")
            };
            return mockWeapons;
        }
    }
}