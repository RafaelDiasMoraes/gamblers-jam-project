using System;
using Game.Scripts.GamePlay.Inventory;
using UnityEngine;

namespace Game.Scripts.GamePlay.Weapons
{
    public class WeaponItem : IItem
    {
        private Action<WeaponItem> _onCooldownChange;
        public WeaponItem(WeaponData weaponData, Action<WeaponItem> onCoolDownUpdated)
        {
            WeaponData = weaponData;
            _onCooldownChange = onCoolDownUpdated;
        }
        
        public WeaponData WeaponData { get; }

        public string Name => WeaponData.itemName;
        public string IconPath => WeaponData.itemPath;
        public int CurrentLevel { get; private set; }
        public bool IsMaxLevel => CurrentLevel == WeaponData.weaponLevels.Length - 1;
        public int CurrentCooldown { get; private set; }
        
        public void LevelUp()
        {
            if (IsMaxLevel)
            {
                return;
            }
            CurrentLevel++;
        }

        public void ReduceCooldown()
        {
            CurrentCooldown--;
            _onCooldownChange?.Invoke(this);
        }

        public void ResetCooldown()
        {
            CurrentCooldown = WeaponData.weaponLevels[CurrentLevel].cooldown;
            _onCooldownChange?.Invoke(this);
        }

        public int GetMaxCooldown()
        {
            return WeaponData.weaponLevels[CurrentLevel].cooldown;
        }
    }
}