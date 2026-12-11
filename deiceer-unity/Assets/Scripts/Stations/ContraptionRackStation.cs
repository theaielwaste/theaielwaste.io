using DeICEer.Core;
using DeICEer.DayCycle;
using DeICEer.Interaction;
using DeICEer.Player;
using UnityEngine;

namespace DeICEer.Stations
{
    public sealed class ContraptionRackStation : MonoBehaviour, IInteractable
    {
        [SerializeField] private ContraptionKind kind = ContraptionKind.CoolerDie;

        public string Prompt => $"[Contraption Rack] E — feed finished piece into {Label(kind)}";
        public bool CanInteract => GameSession.Instance != null &&
                                   GameSession.Instance.Run.Phase == DayPhase.Crafting &&
                                   GameSession.Instance.Run.Inventory.Count > 0;

        public void SetKind(ContraptionKind k) => kind = k;

        public void Interact(PlayerInteractor interactor)
        {
            var session = GameSession.Instance;
            if (session == null) return;
            // Feed the last finished inventory item.
            var idx = session.Run.Inventory.Count - 1;
            session.Run.InsertIntoRack(idx, kind, out _);
            session.NotifyChanged();
        }

        private static string Label(ContraptionKind k) => k switch
        {
            ContraptionKind.CoolerDie => "Cooler Die",
            ContraptionKind.QuietInk => "Quiet Ink",
            ContraptionKind.TimerGrease => "Timer Grease",
            _ => k.ToString()
        };
    }
}
