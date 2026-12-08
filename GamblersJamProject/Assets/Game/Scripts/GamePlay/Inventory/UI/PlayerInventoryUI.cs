using System.Collections.Generic;
using Game.Scripts.GamePlay.Inventory.Component;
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

        private void Initialize(int maxPossibleAmount)
        {
            weaponItems = new InventoryItem[maxPossibleAmount];
            passiveItems = new InventoryItem[maxPossibleAmount];
            for (int i = 0; i < maxPossibleAmount; i++)
            {
                weaponItems[i] = Instantiate(inventoryItemPrefab, weaponItemsRoot);
                passiveItems[i] = Instantiate(inventoryItemPrefab, passiveItemsRoot);
            }
        }
        
        public void PopulateWeapons(List<IItem> weapons, int currentMaxAmount)
        {
            PopulateItems(weapons, currentMaxAmount, weaponItems);
        }

        public void PopulatePassiveItems(List<IItem> passiveItemsData, int currentMaxAmount)
        {
            PopulateItems(passiveItemsData, currentMaxAmount, passiveItems);
        }

        private void PopulateItems(List<IItem> items, int currentMaxAmount, InventoryItem[] itemViewList)
        {
            for (int i = 0; i < itemViewList.Length; i++)
            {
                int index = i;
                bool hasItem = items.Count > i;
                bool hasSlot = currentMaxAmount > i;
                if (hasItem)
                {
                    IItem itemData = items[index];
                    SpriteProvider.Instance.RequestSpriteCallback(itemData.IconPath, sprite =>
                    {
                        itemViewList[index].SetItem(sprite, itemData.Name);
                    });
                    if (!hasSlot)
                    {
                        itemViewList[i].SetDisabledItem();
                    }
                }
                else
                {
                    if (hasSlot)
                    {
                        itemViewList[i].SetEmptyItem();
                    }
                    else
                    {
                        itemViewList[i].gameObject.SetActive(false);
                    }
                }
                
            }
        }
    }
}