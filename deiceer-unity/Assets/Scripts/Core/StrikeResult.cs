namespace DeICEer.Core
{
    public readonly struct StrikeResult
    {
        public bool Success { get; }
        public bool Botched { get; }
        public float BotchChanceUsed { get; }
        public int ValueGained { get; }
        public float StressGained { get; }
        public bool QualityBumped { get; }
        public string Message { get; }

        public StrikeResult(bool success, bool botched, float botchChanceUsed, int valueGained, float stressGained, bool qualityBumped, string message)
        {
            Success = success;
            Botched = botched;
            BotchChanceUsed = botchChanceUsed;
            ValueGained = valueGained;
            StressGained = stressGained;
            QualityBumped = qualityBumped;
            Message = message;
        }
    }
}
