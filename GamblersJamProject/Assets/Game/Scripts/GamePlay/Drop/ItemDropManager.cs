using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Core;
using Game.Scripts.GamePlay.Database;
using Game.Scripts.GamePlay.Drop.UI;
using Game.Scripts.GamePlay.Inventory;
using Game.Scripts.GamePlay.Items;
using Game.Scripts.GamePlay.Items.DescriptionGenerator;
using Game.Scripts.GamePlay.Items.PassiveItems;
using Game.Scripts.GamePlay.TaskManager;
using Game.Scripts.GamePlay.Weapons;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.GamePlay.Drop
{
    public class ItemDropManager : MonoBehaviour
    {
        [SerializeField] 
        private ItemDropUI itemDropUI;
        [SerializeField] 
        private PlayerCharacterController playerCharacterController;

        [SerializeField]
        private IntClockMap memoryClockMap;

        private int _dropRequests;
        private bool _isDropping;
        public static ItemDropManager Instance;
        private PlayerInputActions _playerInputActions;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                throw new Exception("ItemDropManager has already been initialized!");
            }

            Instance = this;
            CheckDropRequest(destroyCancellationToken).Forget();
        }
        
        

        public void RequestDrop()
        {
            _dropRequests++;
        }

        private async UniTask CheckDropRequest(CancellationToken token = default)
        {
            while (!token.IsCancellationRequested)
            {
                await UniTask.Yield(PlayerLoopTiming.Update);
                if (_dropRequests <= 0 || _isDropping)
                {
                    continue;
                }
                _dropRequests--;
                DoDrop(destroyCancellationToken).Forget();
            }
        }

        private async UniTask DoDrop(CancellationToken token = default)
        {
            _isDropping = true;
            BaseItemData[] droppableItems = ItemDataBase.Instance.Items;
            IReadOnlyCollection<IItem> currentWeapons = playerCharacterController.Inventory.Weapons;
            IReadOnlyCollection<IItem> currentPassiveItems = playerCharacterController.Inventory.PassiveItems;
            int maxItemCount = playerCharacterController.Inventory.MaxItemCount;
            bool maxWeaponEquipped = currentWeapons.Count >= maxItemCount;
            bool maxPassiveEquipped = currentPassiveItems.Count >= maxItemCount;
            List<DropItem> tempDropItems = new ();
            foreach (BaseItemData droppableItem in droppableItems)
            {
                Sprite dropItemSprite = await SpriteProvider.Instance.RequestSprite(droppableItem.itemPath, token);
                if (token.IsCancellationRequested)
                {
                    _isDropping = false;
                    return;
                }
                switch (droppableItem)
                {
                    case WeaponData weaponData:
                    {
                        BaseItemData item1 = droppableItem;
                        IItem itemInInventory = currentWeapons.FirstOrDefault(item => item.Name == item1.itemName);
                        bool isNewItem = itemInInventory == null;
                        int level = isNewItem ? -1 : itemInInventory.CurrentLevel;
                        WeaponLevelData currentWeaponLevelData = isNewItem ? null : weaponData.weaponLevels[level]; 
                        WeaponLevelData nextItemWeaponLevelData = weaponData.weaponLevels.Length <= level + 1 ? null 
                            : weaponData.weaponLevels[level + 1];
                        string dropDescription = "TODO";
                        if (maxWeaponEquipped)
                        {
                            if (!isNewItem && nextItemWeaponLevelData != null)
                            {
                                tempDropItems.Add(new DropItem(droppableItem.itemName, dropItemSprite, level,dropDescription));
                            }
                        
                        }
                        else if ((isNewItem || !itemInInventory.IsMaxLevel) && nextItemWeaponLevelData != null )
                        {

                            tempDropItems.Add(new DropItem(droppableItem.itemName, dropItemSprite, level, dropDescription, isNewItem));
                        }
                        continue;
                    }
                    case PassiveItemData passiveItemData:
                    {
                        IItem itemInInventory = currentPassiveItems.FirstOrDefault(item => item.Name == droppableItem.itemName);
                        bool isNewItem = itemInInventory == null;
                        int level = isNewItem ? -1 : itemInInventory.CurrentLevel;
                        PassiveItemEffectTriggerData currentPassiveItemTriggerData = isNewItem ? null : passiveItemData.effectTriggersPerLevel[level]; 
                        PassiveItemEffectTriggerData nextPassiveItemTriggerData = passiveItemData.effectTriggersPerLevel.Length <= level + 1 ? null 
                            : passiveItemData.effectTriggersPerLevel[level + 1];
                        string description = ItemDescriptionGeneratorUtils.GetComparativePassiveItemEffectTriggerDataText(
                            currentPassiveItemTriggerData, nextPassiveItemTriggerData);
                        if (maxPassiveEquipped)
                        {
                            if (!isNewItem && nextPassiveItemTriggerData != null)
                            {
                                tempDropItems.Add(new DropItem(droppableItem.itemName, dropItemSprite, level, 
                                    description));
                            }
                        
                        }
                        else if ((isNewItem || !itemInInventory.IsMaxLevel) && nextPassiveItemTriggerData != null )
                        {

                            tempDropItems.Add(new DropItem(droppableItem.itemName, dropItemSprite, level, 
                                description, isNewItem));
                        }
                        continue;
                    }
                }
            }

            if (!memoryClockMap.ClockIntMap.TryGetValue(GameTaskManager.Instance.CurrentMemoryClockValue, out int max))
            {
                _isDropping = false;
                return;
            }
            List<DropItem> resultDropItems = new ();
            int count = Mathf.Min(max, tempDropItems.Count);
            for (int i = 0; i < count; i++)
            {
                int randomIndex = UnityEngine.Random.Range(0, tempDropItems.Count);
                resultDropItems.Add(tempDropItems[randomIndex]);
                tempDropItems.RemoveAt(randomIndex);
            }

            Time.timeScale = 0;
            itemDropUI.Populate(resultDropItems, OnItemChosen);
            itemDropUI.Open().ToUniTask(cancellationToken: token).Forget();
        }

        private void OnItemChosen(string itemName)
        {
            itemDropUI.Close().ToUniTask().Forget();
            _isDropping = false;
            Time.timeScale = 1;
            if (!ItemDataBase.Instance.ItemData.TryGetValue(itemName, out BaseItemData itemData))
            {
                Debug.LogWarning($"Failed to find Item: {itemName} at ItemDataBase");
                return;
            }

            switch (itemData)
            {
                case WeaponData weaponData:
                    playerCharacterController.Inventory.AddWeapon(weaponData);
                    return;
                case PassiveItemData passiveItemData:
                    playerCharacterController.Inventory.AddPassiveItem(passiveItemData);
                    break;
                default:
                    Debug.LogWarning($"Item type is not defined: {itemName}");
                    break;
            }
        }
        
    }
}