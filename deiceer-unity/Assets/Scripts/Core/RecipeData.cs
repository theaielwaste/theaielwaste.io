namespace DeICEer.Core
{
    /// <summary>Plain data for a forge recipe (ScriptableObject wraps this in Unity).</summary>
    public sealed class RecipeData
    {
        public string Id { get; }
        public string DisplayName { get; }
        public DemandTag Tag { get; }
        public int BaseValue { get; }
        public int ValuePerStrike { get; }
        public float StressPerStrike { get; }
        /// <summary>At or above this stress, botch chance climbs steeply.</summary>
        public float SoftStressThreshold { get; }
        public float HardStressThreshold { get; }
        public int BaseQuality { get; }
        public float ShipHeatOnSuccess { get; }
        public float ShipHeatOnBotch { get; }

        public RecipeData(
            string id,
            string displayName,
            DemandTag tag,
            int baseValue = 10,
            int valuePerStrike = 8,
            float stressPerStrike = 1f,
            float softStressThreshold = 3f,
            float hardStressThreshold = 6f,
            int baseQuality = 1,
            float shipHeatOnSuccess = 0.05f,
            float shipHeatOnBotch = 0.35f)
        {
            Id = id;
            DisplayName = displayName;
            Tag = tag;
            BaseValue = baseValue;
            ValuePerStrike = valuePerStrike;
            StressPerStrike = stressPerStrike;
            SoftStressThreshold = softStressThreshold;
            HardStressThreshold = hardStressThreshold;
            BaseQuality = baseQuality;
            ShipHeatOnSuccess = shipHeatOnSuccess;
            ShipHeatOnBotch = shipHeatOnBotch;
        }
    }
}
