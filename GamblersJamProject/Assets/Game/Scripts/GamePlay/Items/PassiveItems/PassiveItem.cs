using Game.Scripts.GamePlay.Inventory;
using Game.Scripts.GamePlay.Items.PassiveItems.PassiveItemLevels;
using NUnit.Framework;

namespace Game.Scripts.GamePlay.Items.PassiveItems
{
    public class PassiveItem : IItem
    {
        private readonly PlayerCharacterController _playerCharacterController;
        public PassiveItem(PassiveItemData data,  PlayerCharacterController playerCharacterController)
        {
            Data = data;
            EffectTriggers = new IPassiveItemEffectTrigger[data.effectTriggersPerLevel.Length];
            _playerCharacterController = playerCharacterController;
            for (int index = 0; index < Data.effectTriggersPerLevel.Length; index++)
            {
                PassiveItemEffectTriggerData levelData = Data.effectTriggersPerLevel[index];
                EffectTriggers[index] = PassiveItemFactory.CreateEffectTrigger(levelData);
            }
        }
        public PassiveItemData Data { get; private set; }
        public readonly IPassiveItemEffectTrigger[] EffectTriggers;
        public string Name => Data.itemName;
        public string IconPath => Data.itemPath;
        public int CurrentLevel { get; private set; }
        public bool IsMaxLevel => CurrentLevel == EffectTriggers.Length - 1;
        public bool IsNonGlitchedMaxLevel => CurrentLevel == EffectTriggers.Length - 2;
        public bool LevelUp(bool glitchedLevelUp)
        {
            if (IsNonGlitchedMaxLevel && !glitchedLevelUp)
            {
                return false;
            }
            if (IsMaxLevel)
            {
                return false;
            }

            int previousLevel = CurrentLevel;
            if (previousLevel >= 0)
            {
                EffectTriggers[previousLevel].RemoveEffects(_playerCharacterController);
                
            }
            CurrentLevel++;
            ApplyEffects(_playerCharacterController);
            return true;
        }
        

        public void ApplyEffects(PlayerCharacterController playerCharacterController)
        {
            EffectTriggers[CurrentLevel].ApplyEffects(playerCharacterController);
        }
    }
}