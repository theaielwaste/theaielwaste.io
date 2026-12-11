using DeICEer.Core;
using NUnit.Framework;

namespace DeICEer.Tests
{
    public sealed class StrikeCalculatorTests
    {
        [Test]
        public void Early_strikes_have_low_botch_chance()
        {
            var item = new CraftedItem(SliceCatalog.GetRecipe("community-day-pass"));
            var chance = StrikeCalculator.ComputeBotchChance(item);
            Assert.Less(chance, 0.1f);
        }

        [Test]
        public void Botch_chance_rises_with_stress()
        {
            var recipe = SliceCatalog.GetRecipe("community-day-pass");
            var low = new CraftedItem(recipe);
            low.ApplySuccessfulStrike(1, 1f, false);
            var high = new CraftedItem(recipe);
            high.ApplySuccessfulStrike(1, recipe.HardStressThreshold + 1f, false);

            Assert.Greater(StrikeCalculator.ComputeBotchChance(high), StrikeCalculator.ComputeBotchChance(low));
        }

        [Test]
        public void Successful_strike_raises_street_value()
        {
            var item = new CraftedItem(SliceCatalog.GetRecipe("jammer"));
            var before = item.StreetValue;
            var result = StrikeCalculator.Strike(item, new SequenceRandom(0.99f));
            Assert.IsTrue(result.Success);
            Assert.IsFalse(result.Botched);
            Assert.Greater(item.StreetValue, before);
        }

        [Test]
        public void Forced_botch_zeros_value()
        {
            var item = new CraftedItem(SliceCatalog.GetRecipe("jammer"));
            item.ApplySuccessfulStrike(10, 10f, true); // stress way past hard threshold
            var result = StrikeCalculator.Strike(item, new SequenceRandom(0f)); // always botch
            Assert.IsTrue(result.Botched);
            Assert.AreEqual(0, item.StreetValue);
            Assert.IsTrue(item.IsBotched);
        }

        [Test]
        public void Cooler_die_multiplier_reduces_effective_botch_curve()
        {
            var recipe = SliceCatalog.GetRecipe("community-day-pass");
            var item = new CraftedItem(recipe);
            item.ApplySuccessfulStrike(1, 4f, false);
            var normal = StrikeCalculator.ComputeBotchChance(item, 1f);
            var cooled = StrikeCalculator.ComputeBotchChance(item, 0.7f);
            Assert.Less(cooled, normal);
        }
    }
}
