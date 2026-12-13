using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.Linq;
using Game.Scripts.Core;
using Game.Scripts.GamePlay.Database;
using Game.Scripts.GamePlay.Drop.DescriptionGenerator;
using Game.Scripts.GamePlay.Drop.UI;
using Game.Scripts.GamePlay.Inventory;
using Game.Scripts.GamePlay.Items;
using Game.Scripts.GamePlay.Items.PassiveItems;
using Game.Scripts.GamePlay.Stats;
using Game.Scripts.GamePlay.TaskManager;
using Game.Scripts.GamePlay.Weapons;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Scripts.GamePlay.Drop
{
    public class ItemDropManager : MonoBehaviour, IResetComponent
    {
        [SerializeField] 
        private ItemDropUI itemDropUI;
        [SerializeField]
        private Sprite[] glitchedItemSprites;
        [SerializeField] 
        private string[] glitchedNames;
        [SerializeField] 
        private PlayerCharacterController playerCharacterController;

        [SerializeField]
        private IntClockMap memoryClockMap;

        private readonly Queue<bool> _dropRequests = new Queue<bool>();
        private bool _isDropping;
        public static ItemDropManager Instance;
        private PlayerInputActions _playerInputActions;
        private HashSet<GameObject> _chestGameObjects = new ();

        private const float WeaponGlitchLevelDropChanceModifier = 0.1f;
        private const float ItemsGlitchLevelDropChanceModifier = 0.2f;

        public static float ItemDropModifierRate = 24f;
        
        public int TotalDropCount { get; private set; }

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
        
        public void ResetComponent()
        {
            TotalDropCount = 0;
            foreach (GameObject chestGameObject in _chestGameObjects)
            {
                Destroy(chestGameObject);
            }
            _chestGameObjects.Clear();
            _dropRequests.Clear();
            StartCoroutine(itemDropUI.Close());
            _isDropping = false;
        }

        public void IncrementDropCount()
        {
            TotalDropCount++;
        }

        public void RegisterChestGameObject(GameObject chestGameObject)
        {
            _chestGameObjects.Add(chestGameObject);
        }
        
        public void RequestDrop(bool isGlitchedChest = false)
        {
            _dropRequests.Enqueue(isGlitchedChest);
        }
        
        public async UniTask ShowDropItemUI(List<DropItem> dropItems, CancellationToken token = default)
        {
            _isDropping = true;
            UniTaskCompletionSource tcs = new();
            GameplayManager.Instance.IsPaused = true;
            itemDropUI.Populate(dropItems, OnItemChosen);
            await itemDropUI.Open().ToUniTask(cancellationToken: token);
            itemDropUI.OnClose += OnCloseUI;
            await tcs.Task;

            void OnCloseUI()
            {
                tcs.TrySetResult();
                itemDropUI.OnClose -= OnCloseUI;
            }
        }

        private async UniTask CheckDropRequest(CancellationToken token = default)
        {
            while (!token.IsCancellationRequested)
            {
                await UniTask.Yield(PlayerLoopTiming.Update);
                if (_dropRequests.Count <= 0 || _isDropping)
                {
                    continue;
                }
                DoDrop(_dropRequests.Dequeue(), destroyCancellationToken).Forget();
            }
        }

        private async UniTask DoDrop(bool isGlitchedChest, CancellationToken token = default)
        {
            _isDropping = true;
            BaseItemData[] allItems = ItemDataBase.Instance.Items;
            IReadOnlyCollection<IItem> currentWeapons = playerCharacterController.Inventory.Weapons;
            IReadOnlyCollection<IItem> currentPassiveItems = playerCharacterController.Inventory.PassiveItems;
            int maxItemCount = playerCharacterController.Inventory.MaxItemCount;
            bool maxWeaponEquipped = currentWeapons.Count >= maxItemCount;
            bool maxPassiveEquipped = currentPassiveItems.Count >= maxItemCount;
            List<DropItem> tempDropItems = new ();
            foreach (BaseItemData droppableItem in allItems)
            {
                if (!droppableItem.isDroppable)
                {
                    continue;
                }
                if (droppableItem.isGlitchItem && !isGlitchedChest)
                {
                    continue;
                }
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
                        bool isNextMaxLevel = !isNewItem && weaponData.weaponLevels.Length - 2 == level + 1;
                        bool isNextGlitchedMaxLevel = !isNewItem && weaponData.weaponLevels.Length - 1 == level + 1;
                        switch (isNextGlitchedMaxLevel)
                        {
                            case true when !isGlitchedChest:
                            case true when Random.value > WeaponGlitchLevelDropChanceModifier:
                                continue;
                        }
                        WeaponLevelData currentWeaponLevelData = isNewItem ? null : weaponData.weaponLevels[level]; 
                        WeaponLevelData nextItemWeaponLevelData = weaponData.weaponLevels.Length <= level + 1 ? null 
                            : weaponData.weaponLevels[level + 1];
                        string dropDescription = isNewItem ? 
                            WeaponDescriptionGeneratorUtils.GetWeaponLevelDataDescription(nextItemWeaponLevelData, null) :
                            WeaponDescriptionGeneratorUtils.GetWeaponLevelDataDescription(currentWeaponLevelData, nextItemWeaponLevelData);
                        DropItem dropItem = new (droppableItem.itemName, dropItemSprite, level, dropDescription,
                            isNextMaxLevel);
                        dropItem.SetGlitched(isNextGlitchedMaxLevel || weaponData.isGlitchItem);
                        if (maxWeaponEquipped)
                        {
                            if (!isNewItem && nextItemWeaponLevelData != null)
                            {
                                tempDropItems.Add(dropItem);
                            }
                        }
                        else if ((isNewItem || !itemInInventory.IsMaxLevel) && nextItemWeaponLevelData != null )
                        {

                            tempDropItems.Add(dropItem);
                        }
                        continue;
                    }
                    case PassiveItemData passiveItemData:
                    {
                        IItem itemInInventory = currentPassiveItems.FirstOrDefault(item => item.Name == droppableItem.itemName);
                        bool isNewItem = itemInInventory == null;
                        int level = isNewItem ? -1 : itemInInventory.CurrentLevel;
                        bool isNextMaxLevel = !isNewItem && passiveItemData.effectTriggersPerLevel.Length - 2 == level + 1;
                        bool isNextGlitchedMaxLevel = !isNewItem && passiveItemData.effectTriggersPerLevel.Length - 1 == level + 1;
                        switch (isNextGlitchedMaxLevel)
                        {
                            case true when !isGlitchedChest:
                            case true when Random.value > ItemsGlitchLevelDropChanceModifier:
                                continue;
                        }
                        PassiveItemEffectTriggerData currentPassiveItemTriggerData = isNewItem ? null : passiveItemData.effectTriggersPerLevel[level]; 
                        PassiveItemEffectTriggerData nextPassiveItemTriggerData = passiveItemData.effectTriggersPerLevel.Length <= level + 1 ? null 
                            : passiveItemData.effectTriggersPerLevel[level + 1];
                        string description = ItemDescriptionGeneratorUtils.GetComparativePassiveItemEffectTriggerDataText(
                            currentPassiveItemTriggerData, nextPassiveItemTriggerData);
                        DropItem dropItem = new (droppableItem.itemName, dropItemSprite, level,
                            description, isNextMaxLevel);
                        dropItem.SetGlitched(isNextGlitchedMaxLevel);
                        if (maxPassiveEquipped)
                        {
                            if (!isNewItem && nextPassiveItemTriggerData != null)
                            {
                                tempDropItems.Add(dropItem);
                            }
                        
                        }
                        else if ((isNewItem || !itemInInventory.IsMaxLevel) && nextPassiveItemTriggerData != null )
                        {

                            tempDropItems.Add(dropItem);
                        }
                        continue;
                    }
                }
            }

            int max = memoryClockMap.ClockIntMap[GameTaskManager.Instance.CurrentMemoryClockValue];
            List<DropItem> resultDropItems = new ();
            if (isGlitchedChest)
            {
                tempDropItems.AddRange(CreateGlitchedItems(max));
            }
            int count = Mathf.Min(max, tempDropItems.Count);
            for (int i = 0; i < count; i++)
            {
                int randomIndex = UnityEngine.Random.Range(0, tempDropItems.Count);
                DropItem selectedDropItem = tempDropItems[randomIndex];
                selectedDropItem.SetGlitched(selectedDropItem.IsGlitched || i == 3);
                resultDropItems.Add(selectedDropItem);
                tempDropItems.RemoveAt(randomIndex);
            }

            if (resultDropItems.Count == 0)
            {
                resultDropItems.AddRange(CreateGlitchedItems(max));
            }
            
            ShowDropItemUI(resultDropItems, token).Forget();
        }

        private void OnItemChosen(DropItem dropItem)
        {
            OnItemChosenAsync(dropItem, destroyCancellationToken).Forget();
        }

        private async UniTask OnItemChosenAsync(DropItem item, CancellationToken cancellationToken)
        {
            await itemDropUI.Close();
            _isDropping = false;
            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }
            GameplayManager.Instance.IsPaused = false;
            if (item.IsGlitched && item.GlitchedEffect != null)
            {
                GameplayManager.Instance.AddGlitchScore(100);
                DropItem.GlitchEffect glitchEffect = item.GlitchedEffect;
                playerCharacterController.CharacterStats.StatModifierManager.AddStat(glitchEffect.StatsType,
                    glitchEffect.Value, glitchEffect.ModifierType);
                return;
            }
            if (!ItemDataBase.Instance.ItemData.TryGetValue(item.ItemName, out BaseItemData itemData))
            {
                Debug.LogWarning($"Failed to find Item: {item.ItemName} at ItemDataBase");
                return;
            }

            switch (itemData)
            {
                case WeaponData weaponData:
                    playerCharacterController.Inventory.AddWeapon(weaponData, item.IsGlitched);
                    return;
                case PassiveItemData passiveItemData:
                    playerCharacterController.Inventory.AddPassiveItem(passiveItemData, item.IsGlitched);
                    break;
                default:
                    Debug.LogWarning($"Item type is not defined: {item.ItemName}");
                    break;
            }
        }

        private DropItem[] CreateGlitchedItems(int amount)
        {
            DropItem[] glitchedItems = new DropItem[amount];
            List<Sprite> spriteOptions = new (glitchedItemSprites);
            List<string> nameOptions = new(glitchedNames);
            List<StatsType> allStatsType = ((StatsType[])Enum.GetValues(typeof(StatsType))).ToList();
            ModifierType baseGlitchModifierType = ModifierType.BasePercent;
            for (int i = 0; i < amount; i++)
            {
                int randomSpriteIndex = UnityEngine.Random.Range(0, spriteOptions.Count);
                int randomStatIndex = UnityEngine.Random.Range(0, allStatsType.Count);
                int randomNameIndex = UnityEngine.Random.Range(0, nameOptions.Count);
                float randomValue = UnityEngine.Random.Range(1, 11)/100f;
                Sprite randomSprite = spriteOptions[randomSpriteIndex];
                string randomName = nameOptions[randomNameIndex];
                StatsType randomEffect = allStatsType[randomStatIndex];
                DropItem.GlitchEffect glitchEffect = new (randomEffect, baseGlitchModifierType, randomValue);
                string glitchedDescription =
                    ItemDescriptionGeneratorUtils.GetSinglePassiveItemEffectData(randomEffect, randomValue, baseGlitchModifierType,
                        0);
                glitchedItems[i] = new DropItem(randomName, randomSprite, 0, glitchedDescription, glitchEffect:glitchEffect );
                spriteOptions.RemoveAt(randomSpriteIndex);
                allStatsType.RemoveAt(randomStatIndex);
                nameOptions.RemoveAt(randomNameIndex);
            }

            return glitchedItems;
        }
    }
}