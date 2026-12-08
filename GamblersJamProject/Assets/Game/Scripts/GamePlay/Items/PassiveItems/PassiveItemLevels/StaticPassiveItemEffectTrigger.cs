using System;
using Game.Scripts.GamePlay.Stats;

namespace Game.Scripts.GamePlay.Items.PassiveItems.PassiveItemLevels
{
    public class StaticPassiveItemEffectTrigger : BasePassiveItemEffectTrigger
    {
        
        public StaticPassiveItemEffectTrigger(
            PassiveItemEffectDataValues[] effects) : base(effects)
        {
        }

        public override void ApplyEffects(PlayerCharacterController playerCharacterController)
        {
            BaseApply(playerCharacterController);
        }

        public override void RemoveEffects(PlayerCharacterController playerCharacterController)
        {
            BaseRemove(playerCharacterController);
        }

    }
}