namespace DeICEer.Core
{
    public sealed class CraftedItem
    {
        public RecipeData Recipe { get; }
        public float Stress { get; private set; }
        public int StreetValue { get; private set; }
        public int OpQuality { get; private set; }
        public int StrikeCount { get; private set; }
        public bool IsBotched { get; private set; }
        public bool IsFinished { get; private set; }

        public CraftedItem(RecipeData recipe)
        {
            Recipe = recipe;
            StreetValue = recipe.BaseValue;
            OpQuality = recipe.BaseQuality;
            Stress = 0f;
            StrikeCount = 0;
            IsBotched = false;
            IsFinished = false;
        }

        public void ApplySuccessfulStrike(int valueGain, float stressGain, bool qualityBump)
        {
            if (IsBotched || IsFinished) return;
            StrikeCount++;
            StreetValue += valueGain;
            Stress += stressGain;
            if (qualityBump) OpQuality++;
        }

        public void MarkBotched()
        {
            IsBotched = true;
            StreetValue = 0;
            OpQuality = 0;
        }

        public void Finish()
        {
            if (IsBotched) return;
            IsFinished = true;
        }

        public bool CanShip => IsFinished && !IsBotched && StreetValue > 0;
    }
}
