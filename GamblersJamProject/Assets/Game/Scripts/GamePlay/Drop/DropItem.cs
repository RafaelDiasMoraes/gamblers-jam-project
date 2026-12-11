using System;
using Game.Scripts.GamePlay.Drop.DescriptionGenerator;
using Game.Scripts.GamePlay.Stats;
using UnityEngine;

namespace Game.Scripts.GamePlay.Drop
{
    public class DropItem
    {
        public string ItemName {get; private set;}
        public Sprite Sprite {get; private set;}
        public string DropDescription {get; private set;}
        public string LevelText {get; private set;}

        public bool IsGlitched {get; private set;}
        public GlitchEffect GlitchedEffect {get; private set;}

        public DropItem(string itemName, Sprite sprite, int currentLevel, string dropDescription, bool isMaxLevel = false, GlitchEffect glitchEffect = null)
        {
            ItemName = itemName;
            Sprite = sprite;
            DropDescription = dropDescription;
            GlitchedEffect = glitchEffect;
            IsGlitched = GlitchedEffect != null;
            int userFaceLevel = currentLevel + 1;
            int userFacingNextLevel = userFaceLevel + 1;
            LevelText = IsGlitched ? "StackOverflowException" 
                : currentLevel == -1 ? $"{TextGeneratorUtils.ImportantText("New Item")}" 
                : isMaxLevel ? $"{TextGeneratorUtils.LoseText(userFaceLevel.ToString())} > {TextGeneratorUtils.GainText("MAX")}" 
                : $"{TextGeneratorUtils.LoseText(userFaceLevel.ToString())} > {TextGeneratorUtils.GainText(userFacingNextLevel.ToString())}";
        }

        public void SetGlitched(bool isGlitched)
        {
            IsGlitched = isGlitched || GlitchedEffect != null;
            if (IsGlitched)
            {
                LevelText = "StackOverflowException";
            }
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