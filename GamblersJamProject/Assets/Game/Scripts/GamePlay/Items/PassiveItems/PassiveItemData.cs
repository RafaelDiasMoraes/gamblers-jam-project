using UnityEngine;

namespace Game.Scripts.GamePlay.Items.PassiveItems
{
    [CreateAssetMenu(fileName = "PassiveItemData", menuName = "Item/PassiveItemData")]
    public class PassiveItemData : BaseItemData
    {
        public PassiveItemEffectTriggerData[] effectTriggersPerLevel;
    }
}