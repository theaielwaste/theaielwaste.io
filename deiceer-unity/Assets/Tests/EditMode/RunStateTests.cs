using DeICEer.Core;
using NUnit.Framework;

namespace DeICEer.Tests
{
    public sealed class RunStateTests
    {
        [Test]
        public void StartBlank_failure_updates_last_message()
        {
            var run = new RunState(new SequenceRandom(0.99f));
            Assert.IsTrue(run.StartBlank("community-day-pass", out _));
            Assert.IsFalse(run.StartBlank("jammer", out var msg));
            Assert.AreEqual(msg, run.LastMessage);
            StringAssert.Contains("Finish or scrap", run.LastMessage);
        }

        [Test]
        public void Meeting_day1_and_night_advances()
        {
            var rolls = new float[32];
            for (var i = 0; i < rolls.Length; i++) rolls[i] = 0.99f;
            var run = new RunState(new SequenceRandom(rolls));
            Assert.AreEqual(1, run.Day);

            for (var n = 0; n < 2; n++)
            {
                Assert.IsTrue(run.StartBlank("community-day-pass", out _));
                run.Strike();
                run.Strike();
                Assert.IsTrue(run.FinishWorkbench(out _));
                Assert.IsTrue(run.ShipToDemand(0, 0, out _));
            }

            Assert.IsTrue(run.CloseChuteAndResolveNight(out _));
            Assert.AreEqual(DayPhase.DaySummary, run.Phase);
            Assert.IsTrue(run.AdvanceToNextDay(out _));
            Assert.AreEqual(2, run.Day);
        }

        [Test]
        public void Unmet_demands_fail_the_day()
        {
            var run = new RunState(new SequenceRandom(0.5f));
            Assert.IsFalse(run.CloseChuteAndResolveNight(out _));
            Assert.AreEqual(DayPhase.Lost, run.Phase);
            Assert.AreEqual(LoseReason.DemandsUnmet, run.LoseReason);
        }

        [Test]
        public void Inventory_rotate_and_scrap_unblocks_active_slot()
        {
            var run = new RunState(new SequenceRandom(0.99f, 0.99f, 0.99f, 0.99f, 0.99f, 0.99f));
            run.StartBlank("community-day-pass", out _);
            run.FinishWorkbench(out _);
            run.StartBlank("jammer", out _);
            run.FinishWorkbench(out _);
            Assert.AreEqual(2, run.Inventory.Count);
            Assert.AreEqual(DemandTag.Jammer, run.Inventory[run.Inventory.Count - 1].Recipe.Tag);

            Assert.IsTrue(run.RotateInventory(out _));
            Assert.AreEqual(DemandTag.CommunityPass, run.Inventory[run.Inventory.Count - 1].Recipe.Tag);

            Assert.IsTrue(run.ScrapInventoryItem(run.Inventory.Count - 1, out _));
            Assert.AreEqual(1, run.Inventory.Count);
        }

        [Test]
        public void Max_shop_heat_clamps()
        {
            var run = new RunState(new SequenceRandom(0.99f));
            run.AddShopHeat(0.9f);
            run.AddShopHeat(0.2f);
            Assert.AreEqual(RunState.MaxShopHeat, run.ShopHeat);
        }
    }
}
