using System.Text;
using DeICEer.Core;
using DeICEer.DayCycle;
using DeICEer.Player;
using UnityEngine;

namespace DeICEer.UI
{
    /// <summary>Simple IMGUI HUD — Shop Heat / Transfer Timer / tickets / prompts. Copy-safe theming.</summary>
    public sealed class GameHud : MonoBehaviour
    {
        [SerializeField] private PlayerInteractor interactor;

        private void OnGUI()
        {
            var session = GameSession.Instance;
            if (session?.Run == null) return;
            var run = session.Run;

            var box = new GUIStyle(GUI.skin.box) { fontSize = 14, alignment = TextAnchor.UpperLeft, wordWrap = true };
            var label = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true };
            var title = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold };

            GUILayout.BeginArea(new Rect(12, 12, 460, Screen.height - 24));
            GUILayout.BeginVertical(box);

            GUILayout.Label("DeICEer — Undercurrent Workshop", title);
            GUILayout.Label($"Mateo Reyes · Day {run.Day}/{RunState.MaxDay} · {PhaseLabel(run.Phase)}", label);
            GUILayout.Label($"Shop Heat (network exposure): {run.ShopHeat:0.00}/{RunState.MaxShopHeat:0.00}", label);
            GUILayout.Label($"Family Transfer Timer: {run.TransferTimer:0.00}  ·  Family Depth: {run.FamilyDepth}", label);
            GUILayout.Label($"People helped: {run.PeopleHelped}", label);

            GUILayout.Space(6);
            GUILayout.Label("Protection tickets (for others)", title);
            foreach (var d in run.TodaysDemands)
            {
                var mark = d.IsMet ? "[done]" : $"[{d.QuantityFulfilled}/{d.QuantityRequired}]";
                GUILayout.Label($"{mark} {d.RecipientBlurb}  (need {d.Tag}, Q≥{d.MinQuality})", label);
            }

            GUILayout.Space(6);
            GUILayout.Label("Contraption Rack", title);
            GUILayout.Label(
                $"Cooler Die ×{run.Rack.GetStacks(ContraptionKind.CoolerDie)}  ·  Quiet Ink ×{run.Rack.GetStacks(ContraptionKind.QuietInk)}  ·  Timer Grease ×{run.Rack.GetStacks(ContraptionKind.TimerGrease)}",
                label);

            if (run.WorkbenchItem != null)
            {
                var w = run.WorkbenchItem;
                GUILayout.Space(6);
                GUILayout.Label("On the bench", title);
                GUILayout.Label(
                    w.IsBotched
                        ? $"{w.Recipe.DisplayName} — BOTCHED (scrap only)"
                        : $"{w.Recipe.DisplayName}  Value {w.StreetValue}  Quality {w.OpQuality}  Stress {w.Stress:0.0}  Strikes {w.StrikeCount}",
                    label);
            }

            if (run.Inventory.Count > 0)
            {
                GUILayout.Space(4);
                GUILayout.Label("Finished inventory", title);
                var sb = new StringBuilder();
                for (var i = 0; i < run.Inventory.Count; i++)
                {
                    var it = run.Inventory[i];
                    sb.AppendLine($"{i + 1}. {it.Recipe.DisplayName} V{it.StreetValue} Q{it.OpQuality}");
                }
                GUILayout.Label(sb.ToString(), label);
            }

            GUILayout.Space(6);
            GUILayout.Label(run.LastMessage, label);

            if (interactor != null && !string.IsNullOrEmpty(interactor.CurrentPrompt))
                GUILayout.Label($"\n> {interactor.CurrentPrompt}", title);

            if (run.Phase == DayPhase.Won)
                GUILayout.Label("\nWIN — five days cleared. Network held.", title);
            if (run.Phase == DayPhase.Lost)
                GUILayout.Label($"\nLOSE — {run.LoseReason}. {run.LastMessage}", title);

            GUILayout.Space(8);
            GUILayout.Label("WASD move · mouse look · E/Click interact · Esc free cursor", label);
            GUILayout.Label("Drop Counter: Q rotate inventory · Shift+E scrap active piece", label);

            GUILayout.EndVertical();
            GUILayout.EndArea();
        }

        private static string PhaseLabel(DayPhase phase) => phase switch
        {
            DayPhase.MorningBriefing => "Morning",
            DayPhase.Crafting => "Crafting",
            DayPhase.NightResolve => "Night Resolve",
            DayPhase.DaySummary => "Day Summary",
            DayPhase.Won => "Won",
            DayPhase.Lost => "Lost",
            _ => phase.ToString()
        };
    }
}
