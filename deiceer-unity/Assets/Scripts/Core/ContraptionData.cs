namespace DeICEer.Core
{
    public sealed class ContraptionData
    {
        public string Id { get; }
        public string DisplayName { get; }
        public ContraptionKind Kind { get; }
        /// <summary>Magnitude per stack (e.g. 0.15 = 15% stress reduction).</summary>
        public float MagnitudePerStack { get; }
        public int MaxStacks { get; }

        public ContraptionData(string id, string displayName, ContraptionKind kind, float magnitudePerStack, int maxStacks = 3)
        {
            Id = id;
            DisplayName = displayName;
            Kind = kind;
            MagnitudePerStack = magnitudePerStack;
            MaxStacks = maxStacks;
        }
    }
}
