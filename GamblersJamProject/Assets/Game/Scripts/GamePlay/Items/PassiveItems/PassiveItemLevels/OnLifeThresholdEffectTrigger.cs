using System;
using Game.Scripts.GamePlay.Stats;

namespace Game.Scripts.GamePlay.Items.PassiveItems.PassiveItemLevels
{
    public class OnLifeThresholdEffectTrigger : BasePassiveItemEffectTrigger
    {

        private ConditionType _conditionType;
        private float _threshold;
        private bool _isOnThreshold;
        private PlayerCharacterController _playerCharacterController;
        public OnLifeThresholdEffectTrigger(PassiveItemEffectDataValues[] itemEffects, float threshold, ConditionType conditionType) : base(itemEffects)
        {
            if (threshold is < 0 or > 1)
            {
                throw new Exception("Threshold must be between 0 and 1.");
            }
            _threshold = threshold;
            _conditionType = conditionType;
        }

        public override void ApplyEffects(PlayerCharacterController playerCharacterController)
        {
            _playerCharacterController = playerCharacterController;
            float currentHealth = playerCharacterController.CharacterStats.CurrentHealth;
            float currentMaxHealth = playerCharacterController.CharacterStats.CurrentMaxHealthWithModifiers;
            if (currentMaxHealth == 0)
            {
                return;
            }
            float normalizedHealth = currentHealth / currentMaxHealth;
            if (ConditionUtils.CheckConditions(_conditionType, normalizedHealth, _threshold))
            {
                _isOnThreshold = true;
                BaseApply(playerCharacterController);
            }
            playerCharacterController.CharacterStats.OnHealthChange += HandleOnHealthChanged;
        }

        private void HandleOnHealthChanged(float current, float max)
        {
            if (_playerCharacterController == null || max == 0)
            {
                return;
            }
            float normalizedHealth = current/max;
            bool newIsOnThreshold = ConditionUtils.CheckConditions(_conditionType, normalizedHealth, _threshold);

            if (_isOnThreshold != newIsOnThreshold)
            {
                if (_isOnThreshold)
                {
                    BaseRemove(_playerCharacterController);
                }
                else
                {
                    BaseApply(_playerCharacterController);
                }
                _isOnThreshold = newIsOnThreshold;
            }
        }
        

        public override void RemoveEffects(PlayerCharacterController playerCharacterController)
        {
            _isOnThreshold = false;
            playerCharacterController.CharacterStats.OnHealthChange -= HandleOnHealthChanged;
            BaseRemove(playerCharacterController);
        }
    }
}