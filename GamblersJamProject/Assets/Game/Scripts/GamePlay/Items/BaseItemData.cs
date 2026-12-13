using UnityEngine;

namespace Game.Scripts.GamePlay.Items
{
    public class BaseItemData : ScriptableObject
    {
        public string itemName;
        public string itemPath;
        public bool isDroppable;
        public bool isGlitchItem;
    }
}