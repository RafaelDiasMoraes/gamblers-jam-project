using System;
using Game.Scripts.GamePlay.Stats;
using Unity.Mathematics;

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

        public void LevelUpEffects(PlayerCharacterController playerCharacterController, IPassiveItemEffectTrigger oldEffectTrigger)
        {
            if (oldEffectTrigger is not BasePassiveItemEffectTrigger  oldEffect)
            {
                return;
            }
            long[] oldEffectsIds = oldEffect.EffectsIDs;
            int maxOld = Math.Max(oldEffectsIds.Length, EffectsIDs.Length);
            for (int i = 0; i < maxOld; i++)
            {
                EffectsIDs[i] = oldEffectsIds[i];
            }
            if (maxOld < oldEffectsIds.Length)
            {
                for (int i = maxOld; i < oldEffectsIds.Length; i++)
                {
                    PassiveItemEffectDataValues effect = oldEffect.Effects[i];
                    StatsType effectStatType = effect.effect.effectStatsType;
                    playerCharacterController.CharacterStats.StatModifierManager.RemoveStat(effectStatType, oldEffectsIds[i]);
                }
            }
            ApplyEffects(playerCharacterController);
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