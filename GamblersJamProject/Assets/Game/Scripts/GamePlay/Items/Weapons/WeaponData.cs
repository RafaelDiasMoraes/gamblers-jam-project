using Game.Scripts.GamePlay.Items;
using UnityEngine;

namespace Game.Scripts.GamePlay.Weapons
{
    [CreateAssetMenu(fileName = "WeaponData", menuName = "Weapons/WeaponData")]
    public class WeaponData : BaseItemData
    {
        public WeaponLevelData[] weaponLevels;
        public AudioClip onTriggerSfx;
    }
}