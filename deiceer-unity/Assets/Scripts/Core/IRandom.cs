namespace DeICEer.Core
{
    public interface IRandom
    {
        /// <summary>Returns a float in [0, 1).</summary>
        float NextFloat();
    }

    public sealed class SystemRandom : IRandom
    {
        private readonly System.Random _rng;

        public SystemRandom(int? seed = null)
        {
            _rng = seed.HasValue ? new System.Random(seed.Value) : new System.Random();
        }

        public float NextFloat() => (float)_rng.NextDouble();
    }

    /// <summary>Deterministic sequence for tests.</summary>
    public sealed class SequenceRandom : IRandom
    {
        private readonly float[] _values;
        private int _index;

        public SequenceRandom(params float[] values)
        {
            _values = values ?? new float[] { 0f };
        }

        public float NextFloat()
        {
            var v = _values[_index % _values.Length];
            _index++;
            return v;
        }
    }
}
