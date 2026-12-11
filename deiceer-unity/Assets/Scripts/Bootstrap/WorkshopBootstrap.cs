using DeICEer.Core;
using DeICEer.DayCycle;
using DeICEer.Player;
using DeICEer.Stations;
using DeICEer.UI;
using UnityEngine;

namespace DeICEer.Bootstrap
{
    /// <summary>
    /// Builds the vertical-slice workshop at runtime so no binary .unity scene hand-authoring is required.
    /// Attach to an empty GameObject in Bootstrap.unity (or let RuntimeAutoBootstrap spawn it).
    /// </summary>
    public sealed class WorkshopBootstrap : MonoBehaviour
    {
        [SerializeField] private bool buildOnAwake = true;
        private bool _built;

        private void Awake()
        {
            if (buildOnAwake) Build();
        }

        [ContextMenu("Build Workshop")]
        public void Build()
        {
            // Idempotent: Play Mode domain reload or editor rebuild should not stack duplicates.
            TearDownGenerated();

            CreateLighting();
            CreateRoom();
            var player = CreatePlayer();
            CreateStations();
            CreateSessionAndHud(player);
            _built = true;
        }

        private static void TearDownGenerated()
        {
            DestroyIfExists("Workshop");
            DestroyIfExists("Player");
            DestroyIfExists("GameSystems");
            DestroyIfExists("Amber Work Light");
            DestroyIfExists("Fill Light");
            DestroyIfExists("ContraptionRack");
            DestroyIfExists("Workbench");
            DestroyIfExists("HeatLampStation");
            DestroyIfExists("AnvilStation");
            DestroyIfExists("DropCounter");
            DestroyIfExists("NightHatch");
            foreach (var name in new[]
                     {
                         "Prep_Jammer", "Prep_Decoy", "Prep_Badge", "Prep_Cutters", "Prep_Family"
                     })
                DestroyIfExists(name);
        }

        private static void DestroyIfExists(string name)
        {
            var go = GameObject.Find(name);
            if (go == null) return;
            // Always immediate: deferred Destroy breaks GameSession singleton + cursor lock on rebuild.
            Object.DestroyImmediate(go);
        }

        private static void CreateLighting()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.35f, 0.28f, 0.22f);

            var sun = new GameObject("Amber Work Light");
            var light = sun.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.72f, 0.35f);
            light.intensity = 2.2f;
            light.range = 18f;
            sun.transform.position = new Vector3(0f, 2.6f, 0f);

            var fill = new GameObject("Fill Light");
            var fillLight = fill.AddComponent<Light>();
            fillLight.type = LightType.Point;
            fillLight.color = new Color(0.45f, 0.55f, 0.7f);
            fillLight.intensity = 0.8f;
            fillLight.range = 14f;
            fill.transform.position = new Vector3(-2f, 2.2f, -2f);
        }

        private static void CreateRoom()
        {
            var root = new GameObject("Workshop");

            CreatePrim(root.transform, "Floor", PrimitiveType.Cube, new Vector3(0f, -0.1f, 0f), new Vector3(12f, 0.2f, 10f),
                new Color(0.22f, 0.18f, 0.14f));
            CreatePrim(root.transform, "Ceiling", PrimitiveType.Cube, new Vector3(0f, 3.2f, 0f), new Vector3(12f, 0.2f, 10f),
                new Color(0.15f, 0.14f, 0.12f));
            CreatePrim(root.transform, "WallNorth", PrimitiveType.Cube, new Vector3(0f, 1.5f, 5f), new Vector3(12f, 3.2f, 0.2f),
                new Color(0.28f, 0.24f, 0.2f));
            CreatePrim(root.transform, "WallSouth", PrimitiveType.Cube, new Vector3(0f, 1.5f, -5f), new Vector3(12f, 3.2f, 0.2f),
                new Color(0.28f, 0.24f, 0.2f));
            CreatePrim(root.transform, "WallEast", PrimitiveType.Cube, new Vector3(6f, 1.5f, 0f), new Vector3(0.2f, 3.2f, 10f),
                new Color(0.26f, 0.22f, 0.18f));
            CreatePrim(root.transform, "WallWest", PrimitiveType.Cube, new Vector3(-6f, 1.5f, 0f), new Vector3(0.2f, 3.2f, 10f),
                new Color(0.26f, 0.22f, 0.18f));

            // Corkboard / irony poster planes
            CreatePrim(root.transform, "Corkboard", PrimitiveType.Cube, new Vector3(-3.5f, 1.6f, 4.8f), new Vector3(2.2f, 1.4f, 0.08f),
                new Color(0.55f, 0.4f, 0.25f));
            CreatePrim(root.transform, "CEA Hazard Poster", PrimitiveType.Cube, new Vector3(3.2f, 1.7f, 4.85f), new Vector3(1.2f, 1.6f, 0.05f),
                new Color(0.7f, 0.55f, 0.15f));
        }

        private static GameObject CreatePlayer()
        {
            var player = new GameObject("Player");
            player.tag = "Player";
            player.transform.position = new Vector3(0f, 1.0f, -2.5f);

            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.35f;
            controller.center = new Vector3(0f, 0.9f, 0f);

            var pivot = new GameObject("CameraPivot");
            pivot.transform.SetParent(player.transform, false);
            pivot.transform.localPosition = new Vector3(0f, 1.6f, 0f);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(pivot.transform, false);
            var cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.05f;
            cam.fieldOfView = 70f;
            camGo.AddComponent<AudioListener>();

            var fp = player.AddComponent<FirstPersonController>();
            // cameraPivot assigned via serialized field — set through reflection-free public path by re-getting
            var fpSo = new SerializedFieldProxy(fp);
            fpSo.SetTransform("cameraPivot", pivot.transform);

            player.AddComponent<PlayerInteractor>();
            return player;
        }

        private static void CreateStations()
        {
            var heat = CreateStationBody("HeatLampStation", new Vector3(-2.5f, 0.5f, 2.5f), new Vector3(1.2f, 1f, 0.8f),
                new Color(0.85f, 0.35f, 0.15f));
            var forge = heat.AddComponent<ForgeStation>();
            forge.SetRecipe("community-day-pass");

            // Extra blank prep cubes for other recipes
            CreateRecipePrep("Prep_Jammer", new Vector3(-4f, 0.45f, 2.5f), "jammer", new Color(0.3f, 0.55f, 0.75f));
            CreateRecipePrep("Prep_Decoy", new Vector3(-1f, 0.45f, 2.5f), "decoy-crate", new Color(0.55f, 0.45f, 0.3f));
            CreateRecipePrep("Prep_Badge", new Vector3(-2.5f, 0.45f, 3.6f), "work-badge", new Color(0.45f, 0.45f, 0.5f));
            CreateRecipePrep("Prep_Cutters", new Vector3(-4f, 0.45f, 3.6f), "bolt-cutters", new Color(0.5f, 0.5f, 0.55f));
            CreateRecipePrep("Prep_Family", new Vector3(-1f, 0.45f, 3.6f), "family-aid", new Color(0.6f, 0.3f, 0.35f));

            var anvil = CreateStationBody("AnvilStation", new Vector3(0.5f, 0.4f, 2.2f), new Vector3(1.4f, 0.8f, 1f),
                new Color(0.35f, 0.35f, 0.38f));
            anvil.AddComponent<AnvilStation>();

            var rackRoot = new GameObject("ContraptionRack");
            CreateRackSlot(rackRoot.transform, "Rack_CoolerDie", new Vector3(3f, 0.6f, 2f), ContraptionKind.CoolerDie, new Color(0.4f, 0.7f, 0.85f));
            CreateRackSlot(rackRoot.transform, "Rack_QuietInk", new Vector3(3.8f, 0.6f, 2f), ContraptionKind.QuietInk, new Color(0.35f, 0.55f, 0.4f));
            CreateRackSlot(rackRoot.transform, "Rack_TimerGrease", new Vector3(4.6f, 0.6f, 2f), ContraptionKind.TimerGrease, new Color(0.75f, 0.65f, 0.3f));

            var counter = CreateStationBody("DropCounter", new Vector3(2.5f, 0.55f, -2.5f), new Vector3(2f, 1.1f, 0.9f),
                new Color(0.4f, 0.28f, 0.2f));
            counter.AddComponent<DropCounterStation>();

            var hatch = CreateStationBody("NightHatch", new Vector3(-4.5f, 0.35f, -3.5f), new Vector3(1.2f, 0.7f, 1.2f),
                new Color(0.2f, 0.22f, 0.25f));
            hatch.AddComponent<NightHatchStation>();

            // Workbench table prop
            CreatePrim(null, "Workbench", PrimitiveType.Cube, new Vector3(-1f, 0.35f, 2.4f), new Vector3(5.5f, 0.15f, 1.6f),
                new Color(0.32f, 0.22f, 0.14f));
        }

        private static void CreateRecipePrep(string name, Vector3 pos, string recipeId, Color color)
        {
            var go = CreateStationBody(name, pos, new Vector3(0.7f, 0.9f, 0.7f), color);
            go.AddComponent<ForgeStation>().SetRecipe(recipeId);
        }

        private static void CreateRackSlot(Transform parent, string name, Vector3 pos, ContraptionKind kind, Color color)
        {
            var go = CreateStationBody(name, pos, new Vector3(0.55f, 1.2f, 0.55f), color);
            go.transform.SetParent(parent, true);
            go.AddComponent<ContraptionRackStation>().SetKind(kind);
        }

        private static void CreateSessionAndHud(GameObject player)
        {
            var systems = new GameObject("GameSystems");
            systems.AddComponent<GameSession>();
            var hud = systems.AddComponent<GameHud>();
            var interactor = player.GetComponent<PlayerInteractor>();
            var hudSo = new SerializedFieldProxy(hud);
            hudSo.SetObject("interactor", interactor);
        }

        private static GameObject CreateStationBody(string name, Vector3 pos, Vector3 scale, Color color)
        {
            var go = CreatePrim(null, name, PrimitiveType.Cube, pos, scale, color);
            var col = go.GetComponent<Collider>();
            if (col != null) col.isTrigger = false;
            return go;
        }

        private static GameObject CreatePrim(Transform parent, string name, PrimitiveType type, Vector3 pos, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, true);
            go.transform.position = pos;
            go.transform.localScale = scale;
            var renderer = go.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                // Only use URP shaders when a URP pipeline asset is assigned; otherwise Standard/Unlit.
                Shader shader = null;
                if (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline != null)
                {
                    shader = Shader.Find("Universal Render Pipeline/Lit")
                             ?? Shader.Find("Universal Render Pipeline/Simple Lit");
                }

                shader ??= Shader.Find("Standard") ?? Shader.Find("Unlit/Color");
                if (shader != null)
                {
                    var mat = new Material(shader);
                    if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
                    if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
                    renderer.sharedMaterial = mat;
                }
            }

            return go;
        }

        /// <summary>Tiny helper to assign private SerializeFields without editor-only APIs.</summary>
        private sealed class SerializedFieldProxy
        {
            private readonly object _target;

            public SerializedFieldProxy(object target) => _target = target;

            public void SetTransform(string field, Transform value)
            {
                var f = _target.GetType().GetField(field, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                f?.SetValue(_target, value);
            }

            public void SetObject(string field, Object value)
            {
                var f = _target.GetType().GetField(field, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                f?.SetValue(_target, value);
            }
        }
    }
}
