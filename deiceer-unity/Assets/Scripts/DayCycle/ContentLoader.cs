using System.Collections.Generic;
using DeICEer.Contraptions;
using DeICEer.Core;
using DeICEer.Crafting;
using UnityEngine;

namespace DeICEer.DayCycle
{
    /// <summary>
    /// Loads ScriptableObject recipes/contraptions from Resources when present,
    /// otherwise leaves SliceCatalog defaults in place.
    /// </summary>
    public static class ContentLoader
    {
        public const string RecipesPath = "DeICEer/Recipes";
        public const string ContraptionsPath = "DeICEer/Contraptions";

        public static void ApplyFromResources()
        {
            var recipeAssets = Resources.LoadAll<RecipeDefinition>(RecipesPath);
            var contraptionAssets = Resources.LoadAll<ContraptionDefinition>(ContraptionsPath);

            List<RecipeData> recipes = null;
            if (recipeAssets != null && recipeAssets.Length > 0)
            {
                recipes = new List<RecipeData>(recipeAssets.Length);
                foreach (var asset in recipeAssets)
                {
                    if (asset != null)
                        recipes.Add(asset.ToData());
                }
            }

            List<ContraptionData> contraptions = null;
            if (contraptionAssets != null && contraptionAssets.Length > 0)
            {
                contraptions = new List<ContraptionData>(contraptionAssets.Length);
                foreach (var asset in contraptionAssets)
                {
                    if (asset != null)
                        contraptions.Add(asset.ToData());
                }
            }

            if ((recipes != null && recipes.Count > 0) || (contraptions != null && contraptions.Count > 0))
                SliceCatalog.Configure(recipes, contraptions);
        }
    }
}
