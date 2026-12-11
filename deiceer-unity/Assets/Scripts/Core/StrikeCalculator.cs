using System;

namespace DeICEer.Core
{
    /// <summary>
    /// Press-your-luck strike math: each hit raises Street Value; botch odds climb with Stress.
    /// Cooler Die reduces stress gain; never frames Mateo as needing papers for himself.
    /// </summary>
    public static class StrikeCalculator
    {
        /// <summary>
        /// Botch chance from stored Stress only. Cooler Die must reduce stress gain on strike,
        /// not re-scale this curve (avoids double-applying the buff).
        /// </summary>
        public static float ComputeBotchChance(CraftedItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (item.IsBotched || item.IsFinished) return 0f;

            var recipe = item.Recipe;
            var effectiveStress = item.Stress;

            if (effectiveStress < recipe.SoftStressThreshold)
            {
                // Tiny early risk so the first hits feel mostly safe.
                return Math.Clamp(0.02f + effectiveStress * 0.01f, 0f, 0.08f);
            }

            if (effectiveStress < recipe.HardStressThreshold)
            {
                var t = (effectiveStress - recipe.SoftStressThreshold) /
                        Math.Max(0.01f, recipe.HardStressThreshold - recipe.SoftStressThreshold);
                return Math.Clamp(0.08f + t * 0.42f, 0.08f, 0.5f);
            }

            // Past hard threshold: steep climb toward near-certain botch.
            var over = effectiveStress - recipe.HardStressThreshold;
            return Math.Clamp(0.5f + over * 0.18f, 0.5f, 0.95f);
        }

        public static StrikeResult Strike(CraftedItem item, IRandom random, float stressGainMultiplier = 1f)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (random == null) throw new ArgumentNullException(nameof(random));
            if (item.IsBotched)
                return new StrikeResult(false, true, 1f, 0, 0f, false, "Piece already botched — scrap it in-shop.");
            if (item.IsFinished)
                return new StrikeResult(false, false, 0f, 0, 0f, false, "Piece already finished.");

            var chance = ComputeBotchChance(item);
            var roll = random.NextFloat();
            if (roll < chance)
            {
                item.MarkBotched();
                return new StrikeResult(
                    false,
                    true,
                    chance,
                    0,
                    0f,
                    false,
                    "Botch — ink bleed ruined the piece. Scrap it; do not ship.");
            }

            var stressGain = item.Recipe.StressPerStrike * Math.Max(0.05f, stressGainMultiplier);
            var qualityBump = item.StrikeCount > 0 && item.StrikeCount % 2 == 1;
            item.ApplySuccessfulStrike(item.Recipe.ValuePerStrike, stressGain, qualityBump);

            return new StrikeResult(
                true,
                false,
                chance,
                item.Recipe.ValuePerStrike,
                stressGain,
                qualityBump,
                qualityBump
                    ? $"Clean strike. Street Value +{item.Recipe.ValuePerStrike}, Op Quality up."
                    : $"Clean strike. Street Value +{item.Recipe.ValuePerStrike}.");
        }
    }
}
