using Game.Scripts.GamePlay.Items;
using UnityEngine;

namespace Game.Scripts.GamePlay.Weapons
{
    [CreateAssetMenu(fileName = "WeaponData", menuName = "Weapons/WeaponData")]
    public class WeaponData : BaseItemData
    {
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