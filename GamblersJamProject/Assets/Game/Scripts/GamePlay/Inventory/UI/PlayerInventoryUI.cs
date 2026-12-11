using System.Collections.Generic;
using Game.Scripts.GamePlay.Inventory.Component;
using Game.Scripts.GamePlay.Items.PassiveItems;
using Game.Scripts.GamePlay.Weapons;
using UnityEngine;

namespace Game.Scripts.GamePlay.Inventory
{
    public class PlayerInventoryUI : MonoBehaviour
    {
        [SerializeField] private InventoryItem inventoryItemPrefab;
        [SerializeField] private Transform weaponItemsRoot;
        [SerializeField] private Transform passiveItemsRoot;
        [SerializeField] private InventoryItem[] weaponItems;
        [SerializeField] private InventoryItem[] passiveItems;
        
        private readonly Dictionary<string, InventoryItem> _weaponsViewDict = new ();
        private readonly Dictionary<string, InventoryItem> _passiveItemsViewDict = new ();
        

        public void Initialize(int maxPossibleAmount)
        {
            weaponItems = new InventoryItem[maxPossibleAmount];
            passiveItems = new InventoryItem[maxPossibleAmount];
            for (int i = 0; i < maxPossibleAmount; i++)
            {
                weaponItems[i] = Instantiate(inventoryItemPrefab, weaponItemsRoot);
                weaponItems[i].gameObject.SetActive(false);
                passiveItems[i] = Instantiate(inventoryItemPrefab, passiveItemsRoot);
                passiveItems[i].gameObject.SetActive(false);
            }
        }
        
        public void PopulateWeapons(IReadOnlyCollection<IItem> weapons, int currentMaxAmount)
        {
            PopulateItems(weapons, currentMaxAmount, weaponItems, _weaponsViewDict);
        }

        public void UpdateWeapon(IItem weapon)
        {
            if (_weaponsViewDict.TryGetValue(weapon.Name, out InventoryItem view))
            {
                UpdateItem(weapon, view);
            }
        }

        public void PopulatePassiveItems(IReadOnlyCollection<IItem> passiveItemsData, int currentMaxAmount)
        {
            PopulateItems(passiveItemsData, currentMaxAmount, passiveItems, _passiveItemsViewDict);
        }
        
        public void UpdatePassiveItem(IItem passiveItem)
        {
            if (_passiveItemsViewDict.TryGetValue(passiveItem.Name, out InventoryItem view))
            {
                UpdateItem(passiveItem, view);
            }
        }

        private void PopulateItems(IReadOnlyCollection<IItem> items, int currentMaxAmount, InventoryItem[] itemViewList, Dictionary<string, InventoryItem> itemViewDictionary)
        {
            int i = 0;
            itemViewDictionary.Clear();
            foreach (IItem item in items)
            {
                int index = i;
                bool hasSlot = currentMaxAmount > i;
                SpriteProvider.Instance.RequestSpriteCallback(item.IconPath, sprite =>
                {
                    itemViewList[index].SetItem(sprite, item.CurrentLevel);
                    if (item is WeaponItem weaponItem)
                    {
                        itemViewList[index].SetCooldown(weaponItem.CurrentCooldown, weaponItem.GetMaxCooldown());
                    }
                });
                itemViewList[i].gameObject.SetActive(true);
                if (!hasSlot)
                {
                    itemViewList[i].SetDisabledItem();
                }
                itemViewDictionary.TryAdd(item.Name, itemViewList[index]);
                i++;
            }

            for (; i < itemViewList.Length; i++)
            {
                bool hasSlot = currentMaxAmount > i;
                if (hasSlot)
                {
                    itemViewList[i].gameObject.SetActive(true);
                    itemViewList[i].SetEmptyItem();
                }
                else
                {
                    itemViewList[i].gameObject.SetActive(false);
                }
            }
        }
        
        private void UpdateItem(IItem item, InventoryItem inventoryItem)
        {
            inventoryItem.SetData(item.CurrentLevel);
            if (item is WeaponItem weaponItem)
            {
                inventoryItem.SetCooldown(weaponItem.CurrentCooldown, weaponItem.GetMaxCooldown());
            }
        }
    }
}