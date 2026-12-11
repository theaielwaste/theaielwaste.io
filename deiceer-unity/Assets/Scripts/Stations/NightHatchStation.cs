using DeICEer.Core;
using DeICEer.DayCycle;
using DeICEer.Interaction;
using DeICEer.Player;
using UnityEngine;

namespace DeICEer.Stations
{
    public sealed class NightHatchStation : MonoBehaviour, IInteractable
    {
        public string Prompt
        {
            get
            {
                var run = GameSession.Instance?.Run;
                if (run == null) return "[Night Hatch]";
                if (run.Phase == DayPhase.DaySummary)
                    return "[Night Hatch] E — sleep / next day";
                if (run.Phase == DayPhase.Crafting)
                    return "[Night Hatch] E — close chute & resolve night drop";
                return "[Night Hatch]";
            }
        }

        public bool CanInteract
        {
            get
            {
                var run = GameSession.Instance?.Run;
                return run != null && (run.Phase == DayPhase.Crafting || run.Phase == DayPhase.DaySummary);
            }
        }

        public void Interact(PlayerInteractor interactor)
        {
            var session = GameSession.Instance;
            if (session == null) return;
            var run = session.Run;

            if (run.Phase == DayPhase.Crafting)
                run.CloseChuteAndResolveNight(out _);
            else if (run.Phase == DayPhase.DaySummary)
                run.AdvanceToNextDay(out _);

            session.NotifyChanged();
        }
    }
}
