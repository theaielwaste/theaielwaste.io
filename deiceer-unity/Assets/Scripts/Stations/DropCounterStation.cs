using DeICEer.Core;
using DeICEer.DayCycle;
using DeICEer.Interaction;
using DeICEer.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DeICEer.Stations
{
    /// <summary>
    /// Delivery counter — ships the last inventory item into the first matching unmet ticket.
    /// Q rotates inventory; Shift+E scraps the active piece in-shop so a full rack cannot soft-lock the day.
    /// </summary>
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
                return $"[Drop Counter] E — ship ({unmet} open) | Q rotate | Shift+E scrap active";
            }
        }

        public bool CanInteract => GameSession.Instance != null &&
                                   GameSession.Instance.Run.Phase == DayPhase.Crafting &&
                                   GameSession.Instance.Run.Inventory.Count > 0;

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            if (!IsFocusedByPlayer()) return;

            var session = GameSession.Instance;
            if (session == null) return;

            if (keyboard.qKey.wasPressedThisFrame)
            {
                session.Run.RotateInventory(out _);
                session.NotifyChanged();
            }
        }

        public void Interact(PlayerInteractor interactor)
        {
            var session = GameSession.Instance;
            if (session == null) return;
            var run = session.Run;
            if (run.Inventory.Count == 0) return;

            var keyboard = Keyboard.current;
            var invIndex = run.Inventory.Count - 1;

            if (keyboard != null && (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed))
            {
                run.ScrapInventoryItem(invIndex, out _);
                session.NotifyChanged();
                return;
            }

            var item = run.Inventory[invIndex];
            for (var i = 0; i < run.TodaysDemands.Count; i++)
            {
                var d = run.TodaysDemands[i];
                if (d.IsMet) continue;
                if (d.Tag != item.Recipe.Tag) continue;
                if (item.OpQuality < d.MinQuality) continue;
                if (run.ShipToDemand(invIndex, i, out _))
                {
                    session.NotifyChanged();
                    return;
                }
            }

            run.SetLastMessage(
                $"No open ticket accepts {item.Recipe.DisplayName} (Q rotate, Shift+E scrap, or rack it).");
            session.NotifyChanged();
        }

        private bool IsFocusedByPlayer()
        {
            var interactor = FindFirstObjectByType<PlayerInteractor>();
            return interactor != null && ReferenceEquals(interactor.Current, this);
        }
    }
}
