using DeICEer.Core;
using NUnit.Framework;

namespace DeICEer.Tests
{
    public sealed class ScoringAndDemandTests
    {
        [Test]
        public void Day1_has_single_community_demand_for_two_passes()
        {
            var demands = DemandGenerator.ForDay(1);
            Assert.AreEqual(1, demands.Count);
            Assert.AreEqual(DemandTag.CommunityPass, demands[0].Tag);
            Assert.AreEqual(2, demands[0].QuantityRequired);
        }

        [Test]
        public void Quotas_escalate_by_day_five()
        {
            Assert.Greater(DemandGenerator.ForDay(5).Count, DemandGenerator.ForDay(1).Count);
            var d5 = DemandGenerator.ForDay(5);
            var foundTriple = false;
            foreach (var d in d5)
                if (d.Tag == DemandTag.CommunityPass && d.QuantityRequired >= 3)
                    foundTriple = true;
            Assert.IsTrue(foundTriple);
        }

        [Test]
        public void Matching_finished_item_fulfills_ticket()
        {
            var demand = new ProtectionDemand("t", "test", DemandTag.CommunityPass, 1, 1, DemandSource.Community);
            var item = new CraftedItem(SliceCatalog.GetRecipeByTag(DemandTag.CommunityPass));
            item.Finish();
            Assert.IsTrue(demand.TryFulfill(item, out _));
            Assert.IsTrue(demand.IsMet);
            Assert.IsFalse(demand.TryFulfill(item, out _));
        }

        [Test]
        public void Wrong_tag_or_quality_rejected()
        {
            var demand = new ProtectionDemand("t", "test", DemandTag.Jammer, 1, 2, DemandSource.RaidPressure);
            var wrong = new CraftedItem(SliceCatalog.GetRecipeByTag(DemandTag.CommunityPass));
            wrong.Finish();
            Assert.IsFalse(demand.TryFulfill(wrong, out _));

            var lowQ = new CraftedItem(SliceCatalog.GetRecipeByTag(DemandTag.Jammer));
            lowQ.Finish();
            Assert.AreEqual(1, lowQ.OpQuality);
            Assert.IsFalse(demand.TryFulfill(lowQ, out _));
        }

        [Test]
        public void Botched_item_cannot_ship()
        {
            var item = new CraftedItem(SliceCatalog.GetRecipe("community-day-pass"));
            item.MarkBotched();
            item.Finish();
            Assert.IsFalse(item.CanShip);
        }
    }
}
