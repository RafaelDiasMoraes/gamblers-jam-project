namespace Game.Scripts.GamePlay.Inventory
{
    public interface IItem
    {
        public string Name { get; } 
        public string IconPath { get; }
        public int CurrentLevel { get; }
        public bool IsMaxLevel { get; }
        public bool IsNonGlitchedMaxLevel { get; }

        bool LevelUp(bool glitchedLevelUp, bool isDisabled);
    }
}