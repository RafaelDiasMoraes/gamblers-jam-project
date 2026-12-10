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
            PopulateItems(weapons, currentMaxAmount, weaponItems);
        }

        public void PopulatePassiveItems(IReadOnlyCollection<IItem> passiveItemsData, int currentMaxAmount)
        {
            PopulateItems(passiveItemsData, currentMaxAmount, passiveItems);
        }

        private void PopulateItems(IReadOnlyCollection<IItem> items, int currentMaxAmount, InventoryItem[] itemViewList)
        {
            int i = 0;
            foreach (var item in items)
            {
                int index = i;
                bool hasSlot = currentMaxAmount > i;
                SpriteProvider.Instance.RequestSpriteCallback(item.IconPath, sprite =>
                {
                    itemViewList[index].SetItem(sprite, item.CurrentLevel);
                });
                itemViewList[i].gameObject.SetActive(true);
                if (!hasSlot)
                {
                    itemViewList[i].SetDisabledItem();
                }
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
    }
}