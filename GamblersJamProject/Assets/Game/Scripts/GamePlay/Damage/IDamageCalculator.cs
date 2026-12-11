namespace Game.Scripts.GamePlay.Damage
{
    public interface IDamageCalculator
    {
        public DamageResult Calculate(float weaponDamage, float damageModifier, float critChance, float critDamage);
    }
}