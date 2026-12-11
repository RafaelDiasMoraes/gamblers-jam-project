using System;
using Game.Scripts.GamePlay.Stats;

namespace Game.Scripts.GamePlay.Items.PassiveItems.PassiveItemLevels
{
    public class OnHurtPassiveItemEffectTrigger : BasePassiveItemEffectTrigger
    {
        private float _currentHealth;
        private PlayerCharacterController _playerCharacterController;
        public OnHurtPassiveItemEffectTrigger(PassiveItemEffectDataValues[] itemEffects) : base(itemEffects)
        {
        }

        public override void ApplyEffects(PlayerCharacterController playerCharacterController)
        {
            _playerCharacterController = playerCharacterController;
            _currentHealth = playerCharacterController.CharacterStats.CurrentHealth;
            playerCharacterController.CharacterStats.OnHealthChange += HandleOnHealthChanged;
        }

        private void HandleOnHealthChanged(float current, float max)
        {
            if (_playerCharacterController == null)
            {
                return;
            }

            if (current >= _currentHealth)
            {
                return;
            }
            _currentHealth = current;
            
            BaseApply(_playerCharacterController);
        }

        public override void RemoveEffects(PlayerCharacterController playerCharacterController)
        {
            playerCharacterController.CharacterStats.OnHealthChange -= HandleOnHealthChanged;

            BaseRemove(playerCharacterController);
        }
    }
}