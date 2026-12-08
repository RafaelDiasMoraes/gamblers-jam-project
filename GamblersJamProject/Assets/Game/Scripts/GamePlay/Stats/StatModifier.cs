namespace Game.Scripts.GamePlay.Stats
{
    public class StatModifier
    {

        public long ID { get; private set; }

        public float Value { get; set; }

        public ModifierType Type { get; private set; }

        public long EndTimeInTicks { get; set; }
        
        public bool HasEndTime => EndTimeInTicks > 0L;
        

        public StatModifier(long id, float value, ModifierType type, long? endTimeInTicks = null)
        {
            ID = id;
            Value = value;
            Type = type;
            EndTimeInTicks = endTimeInTicks ?? 0L;
        }

        public bool IsTimeEnded(long currentTime)
        {
            return HasEndTime && EndTimeInTicks <= currentTime;
        }
    }
}