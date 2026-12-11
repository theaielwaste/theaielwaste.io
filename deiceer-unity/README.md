# DeICEer (Unity vertical slice)

Working title **DeICEer** — first-person 3D forging / press-your-luck roguelite (GDD v0.3.1). Mateo Reyes is a **legal citizen** forging protection goods **for others** in an Undercurrent basement workshop under CEA pressure.

This folder is a self-contained Unity project living inside `theaielwaste.io` only as a temporary home — move it to its own repository when ready.

## Requirements

- **Unity 6000.0.36f1** (Unity 6 LTS) or compatible 6000.0.x LTS
- **Universal Render Pipeline** and **Input System** packages (pinned in `Packages/manifest.json`)
- Active Input Handling: **Input System Package** (`ProjectSettings` → `activeInputHandler: 1`)

## Open & play

1. Install Unity Hub → add Unity 6 LTS matching `ProjectSettings/ProjectVersion.txt` (or let Hub upgrade within 6000.0.x).
2. **Open** the `deiceer-unity/` folder (not the parent web repo root).
3. First import will resolve URP / Input System from the manifest. If the URP pipeline asset is missing, create one via **Assets → Create → Rendering → URP Asset** and assign it under **Project Settings → Graphics**.
4. Open `Assets/Scenes/Bootstrap.unity` and press **Play**.
5. Optional: **DeICEer → Create Default ScriptableObjects** and **DeICEer → Rebuild Workshop In Open Scene**.

`WorkshopBootstrap` (and `RuntimeAutoBootstrap`) builds the workshop from primitives at runtime — no hand-authored binary scene content is required.

### Controls

| Input | Action |
| --- | --- |
| WASD | Move |
| Mouse | Look (Esc toggles cursor) |
| E / LMB | Interact |
| At anvil | E strike · Shift+E finish · R scrap |
| At Drop Counter | E ship · Q rotate inventory · Shift+E scrap active |

### Stations

- **Colored prep cubes** — start a blank (recipe for recipients)
- **Anvil** — press-your-luck strikes (value up, botch risk up)
- **Contraption Rack** (3 slots) — Cooler Die / Quiet Ink / Timer Grease
- **Drop Counter** — ship finished aid into matching protection tickets
- **Night Hatch** — resolve night drop, then advance day

Win: clear **5 days**. Lose: **Shop Heat** maxed (workshop compromised / Mateo detained) or unmet protection quotas.

## Tests

### Without Unity (verified in CI / this agent environment)

```bash
cd StandaloneLogic
dotnet test DeICEer.Logic.sln
```

This compiles pure C# under `Assets/Scripts/Core` and runs the same NUnit cases as the EditMode suite (strike odds, scoring, quotas, relic stacking, day loop).

### In Unity

Window → General → Test Runner → **EditMode** → Run All (`Assets/Tests/EditMode`).

## Verification status

| Check | Status |
| --- | --- |
| Unity Editor present on build agent | **No** — scene/playmode not executed here |
| Core logic `dotnet test` | Run locally / in PR notes |
| URP render in Editor | Needs Unity open |
| Input System playmode | Needs Unity open |

## Layout

```
deiceer-unity/
  Assets/Scripts/Core     # Pure C# game rules (no UnityEngine)
  Assets/Scripts/...      # FP controller, stations, HUD, bootstrap
  Assets/Tests/EditMode   # Unity Test Runner + shared with StandaloneLogic
  Assets/Editor           # SO + workshop rebuild menu
  StandaloneLogic         # net8.0 test host for Core
  docs/                   # GDD copy (engine locked to Unity)
```

## Fiction / copy rules

Use GDD names only (CEA, Orson Vale, Ameridia, Nia Okonkwo, …). HUD and prompts never frame Mateo as needing a pass or “staying undocumented.” Heat is **Shop Heat / network exposure**.
