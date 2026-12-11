using System;
using System.Collections.Generic;

namespace DeICEer.Core
{
    public enum DayPhase
    {
        MorningBriefing = 0,
        Crafting = 1,
        NightResolve = 2,
        DaySummary = 3,
        Won = 4,
        Lost = 5
    }

    public enum LoseReason
    {
        None = 0,
        ShopHeatMaxed = 1,
        DemandsUnmet = 2
    }

    /// <summary>
    /// Campaign run for the 5-day vertical slice: Shop Heat, Family Transfer Timer, demands, rack.
    /// Heat = CEA suspicion of the workshop/network — never Mateo's citizenship status.
    /// </summary>
    public sealed class RunState
    {
        public const float MaxShopHeat = 1f;
        public const float StartingTransferTimer = 5f;
        public const int MaxDay = 5;

        public int Day { get; private set; }
        public float ShopHeat { get; private set; }
        public float TransferTimer { get; private set; }
        public int FamilyDepth { get; private set; }
        public int PeopleHelped { get; private set; }
        public DayPhase Phase { get; private set; }
        public LoseReason LoseReason { get; private set; }
        public ContraptionRackState Rack { get; }
        public List<ProtectionDemand> TodaysDemands { get; } = new List<ProtectionDemand>();
        public List<CraftedItem> Inventory { get; } = new List<CraftedItem>();
        public CraftedItem WorkbenchItem { get; private set; }
        public string LastMessage { get; private set; } = string.Empty;

        public void SetLastMessage(string message) => LastMessage = message ?? string.Empty;
        public float LastNightRisk { get; private set; }
        public bool LastNightSucceeded { get; private set; }

        private readonly IRandom _random;

        public RunState(IRandom random = null)
        {
            _random = random ?? new SystemRandom();
            Rack = new ContraptionRackState(SliceCatalog.Contraptions);
            Day = 1;
            ShopHeat = 0f;
            TransferTimer = StartingTransferTimer;
            FamilyDepth = 0;
            Phase = DayPhase.MorningBriefing;
            BeginDay(1);
        }

        public void BeginDay(int day)
        {
            Day = day;
            TodaysDemands.Clear();
            TodaysDemands.AddRange(DemandGenerator.ForDay(day));
            Inventory.Clear();
            WorkbenchItem = null;
            Phase = DayPhase.Crafting;
            LastMessage = $"Day {day} — protection tickets are on the corkboard. Forge for others.";
        }

        public bool StartBlank(string recipeId, out string message)
        {
            if (Phase != DayPhase.Crafting)
            {
                message = "Not crafting right now.";
                LastMessage = message;
                return false;
            }

            var recipe = SliceCatalog.GetRecipe(recipeId);
            if (recipe == null)
            {
                message = "Unknown recipe.";
                LastMessage = message;
                return false;
            }

            if (WorkbenchItem != null && !WorkbenchItem.IsBotched && !WorkbenchItem.IsFinished)
            {
                message = "Finish or scrap the piece on the bench first.";
                LastMessage = message;
                return false;
            }

            WorkbenchItem = new CraftedItem(recipe);
            message = $"Blank prepped: {recipe.DisplayName} (for recipients — not Mateo’s papers).";
            LastMessage = message;
            return true;
        }

        public StrikeResult Strike()
        {
            if (WorkbenchItem == null)
            {
                LastMessage = "No blank on the anvil.";
                return new StrikeResult(false, false, 0f, 0, 0f, false, LastMessage);
            }

            var result = StrikeCalculator.Strike(WorkbenchItem, _random, Rack.StressGainMultiplier);
            LastMessage = result.Message;
            return result;
        }

        public bool FinishWorkbench(out string message)
        {
            if (WorkbenchItem == null)
            {
                message = "Nothing to finish.";
                return false;
            }

            if (WorkbenchItem.IsBotched)
            {
                message = "Botched — scrap only. Do not ship.";
                return false;
            }

            WorkbenchItem.Finish();
            Inventory.Add(WorkbenchItem);

            if (WorkbenchItem.OpQuality >= 3 && !WorkbenchItem.IsBotched)
            {
                var refund = Rack.TimerRefundOnPerfect;
                if (refund > 0f)
                {
                    TransferTimer = Math.Min(StartingTransferTimer + 2f, TransferTimer + refund);
                    message = $"Finished {WorkbenchItem.Recipe.DisplayName}. Timer Grease refunded {refund:0.00} on the Transfer Timer.";
                }
                else
                {
                    message = $"Finished {WorkbenchItem.Recipe.DisplayName}. Street Value {WorkbenchItem.StreetValue}, Op Quality {WorkbenchItem.OpQuality}.";
                }
            }
            else
            {
                message = $"Finished {WorkbenchItem.Recipe.DisplayName}. Street Value {WorkbenchItem.StreetValue}, Op Quality {WorkbenchItem.OpQuality}.";
            }

            WorkbenchItem = null;
            LastMessage = message;
            return true;
        }

        public bool ScrapWorkbench(out string message)
        {
            if (WorkbenchItem == null)
            {
                message = "Nothing to scrap.";
                LastMessage = message;
                return false;
            }

            message = WorkbenchItem.IsBotched
                ? "Scrapped botched piece in-shop. Safe — no shipment heat."
                : "Scrapped unfinished piece.";
            WorkbenchItem = null;
            LastMessage = message;
            return true;
        }

        /// <summary>Rotate inventory so a buried piece becomes the active (last) slot.</summary>
        public bool RotateInventory(out string message)
        {
            if (Inventory.Count < 2)
            {
                message = Inventory.Count == 0 ? "Inventory empty." : "Only one finished piece — nothing to rotate.";
                LastMessage = message;
                return false;
            }

            var first = Inventory[0];
            Inventory.RemoveAt(0);
            Inventory.Add(first);
            var top = Inventory[Inventory.Count - 1];
            message = $"Active piece: {top.Recipe.DisplayName} (Q{top.OpQuality}).";
            LastMessage = message;
            return true;
        }

        public bool ScrapInventoryItem(int inventoryIndex, out string message)
        {
            if (inventoryIndex < 0 || inventoryIndex >= Inventory.Count)
            {
                message = "Invalid inventory slot.";
                LastMessage = message;
                return false;
            }

            var item = Inventory[inventoryIndex];
            Inventory.RemoveAt(inventoryIndex);
            message = $"Scrapped {item.Recipe.DisplayName} in-shop. Safe — no shipment heat.";
            LastMessage = message;
            return true;
        }

        public bool InsertIntoRack(int inventoryIndex, ContraptionKind kind, out string message)
        {
            if (inventoryIndex < 0 || inventoryIndex >= Inventory.Count)
            {
                message = "Invalid inventory slot.";
                return false;
            }

            var item = Inventory[inventoryIndex];
            if (!Rack.TryInsert(item, kind, out message))
            {
                LastMessage = message;
                return false;
            }

            Inventory.RemoveAt(inventoryIndex);
            LastMessage = message;
            return true;
        }

        public bool ShipToDemand(int inventoryIndex, int demandIndex, out string message)
        {
            if (inventoryIndex < 0 || inventoryIndex >= Inventory.Count)
            {
                message = "Invalid inventory slot.";
                return false;
            }

            if (demandIndex < 0 || demandIndex >= TodaysDemands.Count)
            {
                message = "Invalid protection ticket.";
                return false;
            }

            var item = Inventory[inventoryIndex];
            var demand = TodaysDemands[demandIndex];

            // Shipping a botch should never happen if CanShip is enforced, but guard + heat spike.
            if (item.IsBotched)
            {
                AddShopHeat(item.Recipe.ShipHeatOnBotch);
                Inventory.RemoveAt(inventoryIndex);
                message = "Shipped botched work — recipients endangered. Shop Heat spiked.";
                LastMessage = message;
                if (ShopHeat >= MaxShopHeat)
                    Fail(LoseReason.ShopHeatMaxed, "Shop Heat maxed — Extractors hit the bench. Mateo detained.");
                return false;
            }

            if (!demand.TryFulfill(item, out message))
            {
                LastMessage = message;
                return false;
            }

            var heat = item.Recipe.ShipHeatOnSuccess * Rack.ShipHeatMultiplier;
            AddShopHeat(heat);
            PeopleHelped++;
            Inventory.RemoveAt(inventoryIndex);

            if (demand.Source == DemandSource.FamilyAid)
                TransferTimer = Math.Min(StartingTransferTimer + 2f, TransferTimer + 0.35f);

            LastMessage = message + $" Shop Heat +{heat:0.00}.";
            if (ShopHeat >= MaxShopHeat)
                Fail(LoseReason.ShopHeatMaxed, "Shop Heat maxed — Extractors hit the bench. Mateo detained.");
            return true;
        }

        public void AddShopHeat(float amount)
        {
            ShopHeat = Math.Clamp(ShopHeat + amount, 0f, MaxShopHeat);
        }

        public bool CloseChuteAndResolveNight(out string message)
        {
            if (Phase != DayPhase.Crafting)
            {
                message = "Night already resolved.";
                return false;
            }

            foreach (var d in TodaysDemands)
            {
                if (!d.IsMet)
                {
                    if (d.Source == DemandSource.RaidPressure)
                        AddShopHeat(0.25f);
                    if (d.Source == DemandSource.FamilyAid)
                    {
                        FamilyDepth++;
                        TransferTimer = Math.Max(0f, TransferTimer - 1f);
                    }
                }
            }

            if (ShopHeat >= MaxShopHeat)
            {
                Fail(LoseReason.ShopHeatMaxed, "Shop Heat maxed during night prep — workshop compromised.");
                message = LastMessage;
                return false;
            }

            var unmet = 0;
            foreach (var d in TodaysDemands)
                if (!d.IsMet) unmet++;

            if (unmet > 0)
            {
                Fail(LoseReason.DemandsUnmet, $"Protection tickets unmet ({unmet}). Network took the hit — day failed.");
                message = LastMessage;
                return false;
            }

            Phase = DayPhase.NightResolve;
            // Risk reflects exposing the network/recipients — not Mateo bluffing a personal ID check.
            LastNightRisk = Math.Clamp(0.05f + ShopHeat * 0.5f, 0.05f, 0.7f);
            var roll = _random.NextFloat();
            LastNightSucceeded = roll >= LastNightRisk;

            if (!LastNightSucceeded)
            {
                AddShopHeat(0.15f);
                message = "Night drop rattled the network. Shop Heat +0.15. Recipients still got the goods.";
            }
            else
            {
                message = "Night hatch clear. Courier window closed quiet.";
            }

            if (ShopHeat >= MaxShopHeat)
            {
                Fail(LoseReason.ShopHeatMaxed, "After the hatch — Extractors traced the chute. Shop burned.");
                message = LastMessage;
                return false;
            }

            Phase = DayPhase.DaySummary;
            TransferTimer = Math.Max(0f, TransferTimer - 0.2f);
            LastMessage = message;
            return true;
        }

        public bool AdvanceToNextDay(out string message)
        {
            if (Phase == DayPhase.Won || Phase == DayPhase.Lost)
            {
                message = LastMessage;
                return false;
            }

            if (Phase != DayPhase.DaySummary)
            {
                message = "Resolve the night first.";
                return false;
            }

            if (Day >= MaxDay)
            {
                Phase = DayPhase.Won;
                message = $"Quiet stretch held. Five days of aid delivered. People helped: {PeopleHelped}. Family Depth: {FamilyDepth}. Transfer Timer: {TransferTimer:0.0}.";
                LastMessage = message;
                return true;
            }

            BeginDay(Day + 1);
            message = LastMessage;
            return true;
        }

        private void Fail(LoseReason reason, string message)
        {
            Phase = DayPhase.Lost;
            LoseReason = reason;
            LastMessage = message;
        }
    }
}
