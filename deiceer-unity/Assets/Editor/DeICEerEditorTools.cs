using DeICEer.Bootstrap;
using DeICEer.Contraptions;
using DeICEer.Core;
using DeICEer.Crafting;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DeICEer.EditorTools
{
    public static class DeICEerEditorTools
    {
        [MenuItem("DeICEer/Create Default ScriptableObjects")]
        public static void CreateScriptableObjects()
        {
            // Resources paths so ContentLoader picks them up at runtime.
            EnsureFolder("Assets/Resources");
            EnsureFolder("Assets/Resources/DeICEer");
            EnsureFolder("Assets/Resources/DeICEer/Recipes");
            EnsureFolder("Assets/Resources/DeICEer/Contraptions");

            SliceCatalog.ResetToDefaults();

            foreach (var recipe in SliceCatalog.Recipes)
            {
                var path = $"Assets/Resources/DeICEer/Recipes/Recipe_{recipe.Id}.asset";
                if (AssetDatabase.LoadAssetAtPath<RecipeDefinition>(path) != null) continue;
                var asset = ScriptableObject.CreateInstance<RecipeDefinition>();
                asset.Id = recipe.Id;
                asset.DisplayName = recipe.DisplayName;
                asset.Tag = recipe.Tag;
                asset.BaseValue = recipe.BaseValue;
                asset.ValuePerStrike = recipe.ValuePerStrike;
                asset.StressPerStrike = recipe.StressPerStrike;
                asset.SoftStressThreshold = recipe.SoftStressThreshold;
                asset.HardStressThreshold = recipe.HardStressThreshold;
                asset.BaseQuality = recipe.BaseQuality;
                asset.ShipHeatOnSuccess = recipe.ShipHeatOnSuccess;
                asset.ShipHeatOnBotch = recipe.ShipHeatOnBotch;
                AssetDatabase.CreateAsset(asset, path);
            }

            foreach (var c in SliceCatalog.Contraptions)
            {
                var path = $"Assets/Resources/DeICEer/Contraptions/Contraption_{c.Id}.asset";
                if (AssetDatabase.LoadAssetAtPath<ContraptionDefinition>(path) != null) continue;
                var asset = ScriptableObject.CreateInstance<ContraptionDefinition>();
                asset.Id = c.Id;
                asset.DisplayName = c.DisplayName;
                asset.Kind = c.Kind;
                asset.MagnitudePerStack = c.MagnitudePerStack;
                asset.MaxStacks = c.MaxStacks;
                AssetDatabase.CreateAsset(asset, path);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("DeICEer: ScriptableObjects created under Assets/Resources/DeICEer/ (loaded by ContentLoader).");
        }

        [MenuItem("DeICEer/Rebuild Workshop In Open Scene")]
        public static void RebuildWorkshop()
        {
            foreach (var existing in Object.FindObjectsByType<WorkshopBootstrap>(FindObjectsSortMode.None))
                Object.DestroyImmediate(existing.gameObject);

            // Clear prior generated content
            var workshop = GameObject.Find("Workshop");
            if (workshop != null) Object.DestroyImmediate(workshop);
            var player = GameObject.Find("Player");
            if (player != null) Object.DestroyImmediate(player);
            var systems = GameObject.Find("GameSystems");
            if (systems != null) Object.DestroyImmediate(systems);

            var go = new GameObject("WorkshopBootstrap");
            var bootstrap = go.AddComponent<WorkshopBootstrap>();
            bootstrap.Build();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("DeICEer: Workshop rebuilt in open scene.");
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parts = path.Split('/');
            var current = parts[0];
            for (var i = 1; i < parts.Length; i++)
            {
                var next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
