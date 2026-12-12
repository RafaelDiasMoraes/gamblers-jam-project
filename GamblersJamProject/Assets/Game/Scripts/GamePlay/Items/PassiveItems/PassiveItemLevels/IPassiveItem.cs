namespace Game.Scripts.GamePlay.Items.PassiveItems.PassiveItemLevels
{
    public interface IPassiveItemEffectTrigger
    {
        void ApplyEffects(PlayerCharacterController playerCharacterController);
        void RemoveEffects(PlayerCharacterController playerCharacterController);
        void LevelUpEffects(PlayerCharacterController playerCharacterController, IPassiveItemEffectTrigger oldEffect);
    }
}