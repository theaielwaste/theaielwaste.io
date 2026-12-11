using DeICEer.Core;
using DeICEer.DayCycle;
using DeICEer.Interaction;
using DeICEer.Player;
using UnityEngine;

namespace DeICEer.Stations
{
    /// <summary>Delivery counter — ships the last inventory item into the first matching unmet ticket.</summary>
    public sealed class DropCounterStation : MonoBehaviour, IInteractable
    {
        public string Prompt
        {
            get
            {
                var run = GameSession.Instance?.Run;
                if (run == null) return "[Drop Counter]";
                var unmet = 0;
                foreach (var d in run.TodaysDemands)
                    if (!d.IsMet) unmet++;
                return $"[Drop Counter] E — ship aid for others ({unmet} tickets open)";
            }
        }

        public bool CanInteract => GameSession.Instance != null &&
                                   GameSession.Instance.Run.Phase == DayPhase.Crafting &&
                                   GameSession.Instance.Run.Inventory.Count > 0;

        public void Interact(PlayerInteractor interactor)
        {
            var session = GameSession.Instance;
            if (session == null) return;
            var run = session.Run;
            var invIndex = run.Inventory.Count - 1;
            var item = run.Inventory[invIndex];

            for (var i = 0; i < run.TodaysDemands.Count; i++)
            {
                var d = run.TodaysDemands[i];
                if (d.IsMet) continue;
                if (d.Tag != item.Recipe.Tag) continue;
                if (run.ShipToDemand(invIndex, i, out _))
                {
                    session.NotifyChanged();
                    return;
                }
            }

            run.ShipToDemand(invIndex, 0, out _);
            session.NotifyChanged();
        }
    }
}
