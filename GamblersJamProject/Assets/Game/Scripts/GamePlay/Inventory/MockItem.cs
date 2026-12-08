namespace Game.Scripts.GamePlay.Inventory
{
    public class MockItem : IItem
    {
        public MockItem(string iconPath, string name)
        {
            IconPath = iconPath;
            Name = name;
        }

        public string Name { get; }
        public string IconPath { get; }
        public int CurrentLevel { get; }
    }
}