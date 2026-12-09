using UnityEngine;

namespace Game.Scripts.GamePlay.Drop
{
    public class DropItem
    {
        public string ItemName {get; private set;}
        public Sprite Sprite {get; private set;}
        public string DropDescription {get; private set;}
        public int CurrentLevel {get; private set;}
        public bool IsNewItem {get; private set;}

        public DropItem(string itemName, Sprite sprite, int currentLevel, string dropDescription, bool isNewItem = false)
        {
            ItemName = itemName;
            Sprite = sprite;
            CurrentLevel = currentLevel;
            DropDescription = dropDescription;
            IsNewItem = isNewItem;
        }

    }
}