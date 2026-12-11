using System.Collections.Generic;

namespace DeICEer.Core
{
    /// <summary>Vertical-slice recipe and contraption definitions. Defaults are code; Unity may override via Configure.</summary>
    public static class SliceCatalog
    {
        private static readonly IReadOnlyList<RecipeData> DefaultRecipes = new List<RecipeData>
        {
            new RecipeData(
                "community-day-pass",
                "Community Day Pass",
                DemandTag.CommunityPass,
                baseValue: 12,
                valuePerStrike: 7,
                stressPerStrike: 1f,
                softStressThreshold: 3f,
                hardStressThreshold: 5.5f),
            new RecipeData(
                "work-badge",
                "Work Badge",
                DemandTag.WorkBadge,
                baseValue: 14,
                valuePerStrike: 8,
                stressPerStrike: 1.1f,
                softStressThreshold: 2.8f,
                hardStressThreshold: 5.2f),
            new RecipeData(
                "jammer",
                "Jammer",
                DemandTag.Jammer,
                baseValue: 18,
                valuePerStrike: 9,
                stressPerStrike: 1.25f,
                softStressThreshold: 2.5f,
                hardStressThreshold: 5f,
                shipHeatOnSuccess: 0.08f,
                shipHeatOnBotch: 0.45f),
            new RecipeData(
                "decoy-crate",
                "Transfer Decoy Crate",
                DemandTag.DecoyCrate,
                baseValue: 16,
                valuePerStrike: 8,
                stressPerStrike: 1.05f,
                softStressThreshold: 3.2f,
                hardStressThreshold: 6f,
                shipHeatOnSuccess: 0.06f,
                shipHeatOnBotch: 0.4f),
            new RecipeData(
                "bolt-cutters",
                "Bolt Cutters",
                DemandTag.BoltCutters,
                baseValue: 15,
                valuePerStrike: 8,
                stressPerStrike: 1.15f),
            new RecipeData(
                "family-aid",
                "Family Aid Packet",
                DemandTag.FamilyAid,
                baseValue: 20,
                valuePerStrike: 10,
                stressPerStrike: 1.2f,
                softStressThreshold: 2.8f,
                hardStressThreshold: 5.5f)
        };

        private static readonly IReadOnlyList<ContraptionData> DefaultContraptions = new List<ContraptionData>
        {
            new ContraptionData("cooler-die", "Cooler Die", ContraptionKind.CoolerDie, 0.15f, 3),
            new ContraptionData("quiet-ink", "Quiet Ink", ContraptionKind.QuietInk, 0.2f, 3),
            new ContraptionData("timer-grease", "Timer Grease", ContraptionKind.TimerGrease, 0.25f, 3)
        };

        private static IReadOnlyList<RecipeData> _recipes = DefaultRecipes;
        private static IReadOnlyList<ContraptionData> _contraptions = DefaultContraptions;

        public static IReadOnlyList<RecipeData> Recipes => _recipes;
        public static IReadOnlyList<ContraptionData> Contraptions => _contraptions;

        /// <summary>Replace active definitions (e.g. from ScriptableObjects). Pass null to keep a side unchanged.</summary>
        public static void Configure(IReadOnlyList<RecipeData> recipes, IReadOnlyList<ContraptionData> contraptions)
        {
            if (recipes != null && recipes.Count > 0)
                _recipes = recipes;
            if (contraptions != null && contraptions.Count > 0)
                _contraptions = contraptions;
        }

        public static void ResetToDefaults()
        {
            _recipes = DefaultRecipes;
            _contraptions = DefaultContraptions;
        }

        public static RecipeData GetRecipe(string id)
        {
            foreach (var r in Recipes)
                if (r.Id == id) return r;
            return null;
        }

        public static RecipeData GetRecipeByTag(DemandTag tag)
        {
            foreach (var r in Recipes)
                if (r.Tag == tag) return r;
            return null;
        }
    }
}
