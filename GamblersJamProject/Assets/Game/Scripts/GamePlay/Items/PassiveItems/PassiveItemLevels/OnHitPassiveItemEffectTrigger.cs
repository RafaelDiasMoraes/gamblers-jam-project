namespace Game.Scripts.GamePlay.Items.PassiveItems.PassiveItemLevels
{
    public class OnHitPassiveItemEffectTrigger : BasePassiveItemEffectTrigger
    {
        //todo
        private readonly int _onHitCount;
        public OnHitPassiveItemEffectTrigger(PassiveItemEffectDataValues[] itemEffects, int onHitCount) : base(itemEffects)
        {
            _onHitCount = onHitCount;
        }

        public override void ApplyEffects(PlayerCharacterController playerCharacterController)
        {
        }

        public override void RemoveEffects(PlayerCharacterController playerCharacterController)
        {
            throw new System.NotImplementedException();
        }
    }
}