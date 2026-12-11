using UnityEngine;

namespace DeICEer.Bootstrap
{
    /// <summary>
    /// Ensures a workshop exists even if the scene is empty (first open / missing YAML scene).
    /// </summary>
    public static class RuntimeAutoBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureWorkshop()
        {
            if (Object.FindFirstObjectByType<WorkshopBootstrap>() != null) return;
            if (Object.FindFirstObjectByType<DayCycle.GameSession>() != null) return;

            var go = new GameObject("WorkshopBootstrap");
            go.AddComponent<WorkshopBootstrap>();
        }
    }
}
