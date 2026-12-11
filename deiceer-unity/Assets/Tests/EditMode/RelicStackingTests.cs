using DeICEer.Core;
using NUnit.Framework;

namespace DeICEer.Tests
{
    public sealed class RelicStackingTests
    {
        private static CraftedItem FinishedPass()
        {
            var item = new CraftedItem(SliceCatalog.GetRecipe("community-day-pass"));
            item.Finish();
            return item;
        }

        [Test]
        public void Inserting_finished_item_stacks_contraption()
        {
            var rack = new ContraptionRackState(SliceCatalog.Contraptions);
            Assert.IsTrue(rack.TryInsert(FinishedPass(), ContraptionKind.CoolerDie, out _));
            Assert.AreEqual(1, rack.GetStacks(ContraptionKind.CoolerDie));
            Assert.Less(rack.StressGainMultiplier, 1f);
        }

        [Test]
        public void Stacks_are_capped()
        {
            var rack = new ContraptionRackState(SliceCatalog.Contraptions);
            for (var i = 0; i < 3; i++)
                Assert.IsTrue(rack.TryInsert(FinishedPass(), ContraptionKind.QuietInk, out _));
            Assert.IsFalse(rack.TryInsert(FinishedPass(), ContraptionKind.QuietInk, out _));
            Assert.AreEqual(3, rack.GetStacks(ContraptionKind.QuietInk));
        }

        [Test]
        public void Quiet_ink_reduces_ship_heat_multiplier()
        {
            var rack = new ContraptionRackState(SliceCatalog.Contraptions);
            rack.TryInsert(FinishedPass(), ContraptionKind.QuietInk, out _);
            Assert.Less(rack.ShipHeatMultiplier, 1f);
        }

        [Test]
        public void Botched_item_cannot_feed_rack()
        {
            var rack = new ContraptionRackState(SliceCatalog.Contraptions);
            var item = new CraftedItem(SliceCatalog.GetRecipe("jammer"));
            item.MarkBotched();
            Assert.IsFalse(rack.TryInsert(item, ContraptionKind.TimerGrease, out _));
        }
    }
}
