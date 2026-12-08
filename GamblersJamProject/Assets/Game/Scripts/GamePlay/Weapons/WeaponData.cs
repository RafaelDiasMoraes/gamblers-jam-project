using Game.Scripts.GamePlay.Inventory;
using UnityEngine;

namespace Game.Scripts.GamePlay.Weapons
{
    [CreateAssetMenu(fileName = "WeaponData", menuName = "Weapons/WeaponData")]
    public class WeaponData : ScriptableObject, IItem
    {
        public string Name => weaponName;
        public string IconPath => iconPath;

        public string weaponName;
        public string iconPath;
        public int cooldown;
        public int baseMultishot;
        public SpreadType spreadType;
        public WeaponLevelData[] weaponLevels;
    }

    public enum SpreadType
    {
        Linear,
        SideBySide,
        Cone,
        Circular,
    }
}