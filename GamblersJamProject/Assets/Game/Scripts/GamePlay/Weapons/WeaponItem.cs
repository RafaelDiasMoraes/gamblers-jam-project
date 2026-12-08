using Game.Scripts.GamePlay.Inventory;
using UnityEngine;

namespace Game.Scripts.GamePlay.Weapons
{
    public class WeaponItem : IItem
    {
        public WeaponItem(WeaponData weaponData)
        {
            WeaponData = weaponData;
        }
        
        public WeaponData WeaponData { get; }

        public string Name => WeaponData.weaponName;
        public string IconPath => WeaponData.iconPath;
        public int CurrentLevel => currentLevel;
        public int CurrentCooldown => currentCooldown;

        [SerializeField] private int currentLevel;
        [SerializeField] private int currentCooldown;
        
        public void LevelUp()
        {
            currentLevel++;
        }

        public void ReduceCooldown()
        {
            currentCooldown--;
        }

        public void ResetCooldown()
        {
            currentCooldown = WeaponData.weaponLevels[currentLevel].cooldown;
        }
    }
}