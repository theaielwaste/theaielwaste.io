using DeICEer.Core;
using DeICEer.DayCycle;
using DeICEer.Interaction;
using DeICEer.Player;
using UnityEngine;

namespace DeICEer.Stations
{
    /// <summary>Blank prep — choose a recipe meant for recipients.</summary>
    public sealed class ForgeStation : MonoBehaviour, IInteractable
    {
        [SerializeField] private string recipeId = "community-day-pass";
        [SerializeField] private string stationLabel = "Heat lamp / blank prep";

        public string Prompt => $"[{stationLabel}] E/Click — prep {RecipeLabel}";
        public bool CanInteract => GameSession.Instance != null &&
                                   GameSession.Instance.Run.Phase == DayPhase.Crafting;

        private string RecipeLabel
        {
            get
            {
                var r = SliceCatalog.GetRecipe(recipeId);
                return r != null ? r.DisplayName : recipeId;
            }
        }

        public void SetRecipe(string id) => recipeId = id;

        public void Interact(PlayerInteractor interactor)
        {
            var session = GameSession.Instance;
            if (session == null) return;
            session.Run.StartBlank(recipeId, out _);
            session.NotifyChanged();
        }
    }
}
