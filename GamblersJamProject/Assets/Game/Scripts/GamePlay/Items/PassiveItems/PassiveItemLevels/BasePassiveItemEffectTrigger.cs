using Game.Scripts.GamePlay.Stats;

namespace Game.Scripts.GamePlay.Items.PassiveItems.PassiveItemLevels
{
    public abstract class BasePassiveItemEffectTrigger : IPassiveItemEffectTrigger
    {
        protected PassiveItemEffectDataValues[] Effects;
        protected long[] EffectsIDs;

        protected BasePassiveItemEffectTrigger(PassiveItemEffectDataValues[] itemEffects)
        {
            EffectsIDs = new long[itemEffects.Length];
            Effects = itemEffects;
        }

        public abstract void ApplyEffects(PlayerCharacterController playerCharacterController);
        public abstract void RemoveEffects(PlayerCharacterController playerCharacterController);

        protected void BaseApply(PlayerCharacterController playerCharacterController)
        {
            for (int i = 0; i < Effects.Length; i++)
            {
                PassiveItemEffectDataValues effect = Effects[i];
                long effectId = EffectsIDs[i];
                EffectsIDs[i] = effect.ApplyEffect(playerCharacterController, effectId);
            }
        }

        protected void BaseRemove(PlayerCharacterController playerCharacterController)
        {
            for (int i = 0; i < Effects.Length; i++)
            {
                PassiveItemEffectDataValues effect = Effects[i];
                StatsType effectStatType = effect.effect.effectStatsType;
                playerCharacterController.CharacterStats.StatModifierManager.RemoveStat(effectStatType, EffectsIDs[i]);
            }
        }
    }
}