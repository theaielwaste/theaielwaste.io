using System;
using System.Collections.Generic;

namespace DeICEer.Core
{
    /// <summary>Passive, stackable buffs unlocked by feeding finished items into the rack.</summary>
    public sealed class ContraptionRackState
    {
        private readonly Dictionary<ContraptionKind, int> _stacks = new Dictionary<ContraptionKind, int>();
        private readonly Dictionary<ContraptionKind, ContraptionData> _defs = new Dictionary<ContraptionKind, ContraptionData>();

        public ContraptionRackState(IEnumerable<ContraptionData> definitions)
        {
            foreach (var def in definitions)
                _defs[def.Kind] = def;
        }

        public int GetStacks(ContraptionKind kind) =>
            _stacks.TryGetValue(kind, out var n) ? n : 0;

        public float GetMagnitude(ContraptionKind kind)
        {
            if (!_defs.TryGetValue(kind, out var def)) return 0f;
            return GetStacks(kind) * def.MagnitudePerStack;
        }

        /// <summary>Insert a finished (non-botched) item; consumes it for one stack of a mapped buff.</summary>
        public bool TryInsert(CraftedItem item, ContraptionKind target, out string message)
        {
            if (item == null)
            {
                message = "Nothing to insert.";
                return false;
            }

            if (!item.CanShip)
            {
                message = item.IsBotched
                    ? "Botched work cannot feed the rack."
                    : "Finish the piece before racking it.";
                return false;
            }

            if (!_defs.TryGetValue(target, out var def))
            {
                message = "Unknown contraption slot.";
                return false;
            }

            var current = GetStacks(target);
            if (current >= def.MaxStacks)
            {
                message = $"{def.DisplayName} is already at max stacks ({def.MaxStacks}).";
                return false;
            }

            _stacks[target] = current + 1;
            message = $"{def.DisplayName} stacked ({current + 1}/{def.MaxStacks}).";
            return true;
        }

        /// <summary>Multiplier applied to stress gain (Cooler Die lowers it).</summary>
        public float StressGainMultiplier
        {
            get
            {
                var reduction = Math.Clamp(GetMagnitude(ContraptionKind.CoolerDie), 0f, 0.75f);
                return 1f - reduction;
            }
        }

        /// <summary>Multiplier applied to shop heat when shipping successful aid.</summary>
        public float ShipHeatMultiplier
        {
            get
            {
                var reduction = Math.Clamp(GetMagnitude(ContraptionKind.QuietInk), 0f, 0.8f);
                return 1f - reduction;
            }
        }

        public float TimerRefundOnPerfect => Math.Clamp(GetMagnitude(ContraptionKind.TimerGrease), 0f, 2f);
    }
}
