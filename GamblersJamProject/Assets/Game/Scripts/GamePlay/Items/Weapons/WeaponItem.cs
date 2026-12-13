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
        public bool IsNonGlitchedMaxLevel => CurrentLevel == WeaponData.weaponLevels.Length - 2;
        public int CurrentCooldown { get; private set; }
        
        public bool LevelUp(bool glitchedLevelUp, bool isDisabled)
        {
            if (IsNonGlitchedMaxLevel && !glitchedLevelUp)
            {
                return false;
            }
            if (IsMaxLevel)
            {
                return false;
            }

            CurrentLevel++;
            return true;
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