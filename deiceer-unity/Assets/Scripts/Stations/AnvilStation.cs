using DeICEer.Core;
using DeICEer.DayCycle;
using DeICEer.Interaction;
using DeICEer.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DeICEer.Stations
{
    /// <summary>Press-your-luck striking. Hold Shift+E to finish; R to scrap.</summary>
    public sealed class AnvilStation : MonoBehaviour, IInteractable
    {
        private bool _handledHotkeyThisFrame;

        public string Prompt
        {
            get
            {
                var run = GameSession.Instance?.Run;
                if (run?.WorkbenchItem == null)
                    return "[Anvil] Prep a blank at the heat lamp first";
                if (run.WorkbenchItem.IsBotched)
                    return "[Anvil] E — scrap botched piece (safe)";
                var chance = StrikeCalculator.ComputeBotchChance(run.WorkbenchItem);
                return $"[Anvil] E — strike (botch ~{chance * 100f:0}%) | Shift+E finish | R scrap";
            }
        }

        public bool CanInteract => GameSession.Instance != null &&
                                   GameSession.Instance.Run.Phase == DayPhase.Crafting;

        private void LateUpdate()
        {
            _handledHotkeyThisFrame = false;
        }

        private void Update()
        {
            // R scraps without requiring E/click (prompt and README promise standalone R).
            var keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.rKey.wasPressedThisFrame) return;
            if (!CanInteract || !IsFocusedByPlayer()) return;

            var session = GameSession.Instance;
            if (session == null || session.Run.WorkbenchItem == null) return;
            session.Run.ScrapWorkbench(out _);
            session.NotifyChanged();
            _handledHotkeyThisFrame = true;
        }

        public void Interact(PlayerInteractor interactor)
        {
            if (!CanInteract) return;
            var keyboard = Keyboard.current;
            // Same-frame R+E: scrap wins via Update; skip strike/finish.
            if (_handledHotkeyThisFrame || (keyboard != null && keyboard.rKey.wasPressedThisFrame))
                return;

            var session = GameSession.Instance;
            if (session == null) return;
            var run = session.Run;

            if (run.WorkbenchItem != null && run.WorkbenchItem.IsBotched)
            {
                run.ScrapWorkbench(out _);
                session.NotifyChanged();
                return;
            }

            if (keyboard != null && (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed))
            {
                run.FinishWorkbench(out _);
                session.NotifyChanged();
                return;
            }

            run.Strike();
            session.NotifyChanged();
        }

        private bool IsFocusedByPlayer()
        {
            var interactor = FindFirstObjectByType<PlayerInteractor>();
            return interactor != null && ReferenceEquals(interactor.Current, this);
        }
    }
}
