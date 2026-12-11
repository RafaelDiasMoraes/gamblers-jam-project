namespace Game.Scripts.GamePlay.Stats
{
    public class StatModifier
    {

        public long ID { get; private set; }

        public float Value { get; set; }

        public ModifierType Type { get; private set; }

        public float EndTime { get; set; }
        
        public bool HasEndTime => EndTime > 0f;
        

        public StatModifier(long id, float value, ModifierType type, float? endTime = null)
        {
            ID = id;
            Value = value;
            Type = type;
            EndTime = endTime ?? 0f;
        }

        public bool IsTimeEnded(float currentTime)
        {
            return HasEndTime && EndTime <= currentTime;
        }
    }
}