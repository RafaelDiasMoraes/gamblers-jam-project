using System;

namespace Game.Scripts.Core
{
    public class SimpleSnowflakeIdGenerator
    {
        private const int TimestampBits = 41;
        private const int SequenceBits = 22;
        private const long MaxSequence = (1L << SequenceBits) - 1;
        private long TimestampMask = (1L << TimestampBits) - 1;
        private readonly object _lock = new ();
        private long _lastTimestamp = -1L;
        private long _sequence;

        public long NextId()
        {
            lock (_lock)
            {
                long timestamp = DateTime.UtcNow.Ticks;
                if (timestamp == _lastTimestamp)
                {
                    _sequence = _sequence + 1 & MaxSequence;
                    if (_sequence == 0)
                    {
                        while (timestamp == _lastTimestamp)
                        {
                            timestamp = DateTime.UtcNow.Ticks;
                        }
                    }
                }
                else
                {
                    _sequence = 0;
                }
                _lastTimestamp = timestamp;
                return ((timestamp & TimestampMask) << SequenceBits) | _sequence;
            }
        }
        
    }
}