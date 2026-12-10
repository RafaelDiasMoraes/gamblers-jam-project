using Game.Scripts.GamePlay.Stats;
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

        public bool IsGlitched {get; private set;}
        public GlitchEffect GlitchedEffect {get; private set;}

        public DropItem(string itemName, Sprite sprite, int currentLevel, string dropDescription, bool isNewItem = false, GlitchEffect glitchEffect = null)
        {
            ItemName = itemName;
            Sprite = sprite;
            CurrentLevel = currentLevel;
            DropDescription = dropDescription;
            IsNewItem = isNewItem;
            GlitchedEffect = glitchEffect;
            IsGlitched = GlitchedEffect != null;
        }

        public void SetGlitched(bool isGlitched)
        {
            IsGlitched = isGlitched || GlitchedEffect != null;
        }

        public class GlitchEffect
        {
            public GlitchEffect(StatsType statsType, ModifierType modifierType, float value)
            {
                StatsType = statsType;
                ModifierType = modifierType;
                Value = value;
            }

            public StatsType StatsType{get; private set;}
            public ModifierType ModifierType {get; private set;}
            public float Value {get; private set;}
        }
    }
}