using DeICEer.Core;
using UnityEngine;

namespace DeICEer.Crafting
{
    [CreateAssetMenu(menuName = "DeICEer/Recipe", fileName = "Recipe_")]
    public sealed class RecipeDefinition : ScriptableObject
    {
        public string Id = "community-day-pass";
        public string DisplayName = "Community Day Pass";
        public DemandTag Tag = DemandTag.CommunityPass;
        public int BaseValue = 12;
        public int ValuePerStrike = 7;
        public float StressPerStrike = 1f;
        public float SoftStressThreshold = 3f;
        public float HardStressThreshold = 5.5f;
        public int BaseQuality = 1;
        public float ShipHeatOnSuccess = 0.05f;
        public float ShipHeatOnBotch = 0.35f;

        public RecipeData ToData() => new RecipeData(
            Id,
            DisplayName,
            Tag,
            BaseValue,
            ValuePerStrike,
            StressPerStrike,
            SoftStressThreshold,
            HardStressThreshold,
            BaseQuality,
            ShipHeatOnSuccess,
            ShipHeatOnBotch);
    }
}
