namespace Game.Scripts.GamePlay.Inventory
{
    public interface IItem
    {
        public string Name { get; } 
        public string IconPath { get; }
        public int CurrentLevel { get; }

        void LevelUp();
    }
}