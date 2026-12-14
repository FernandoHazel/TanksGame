# AGENTS.md

## Project snapshot
- Unity driving/adventure prototype (Windows/Android/iOS target). Unity **6000.3.11f1** (`ProjectSettings/ProjectVersion.txt`), URP 17.3 (`Packages/manifest.json`).
- Current playable/prototype scene: `Assets/Scenes/Control Prototype.unity` (only scene in `Assets/Scenes/`).
- Core code: `Assets/Scripts/DriveController.cs` (WheelCollider vehicle, FWD/RWD/AWD), `CameraController.cs`, `GameManager.cs`/`UIManager.cs` (singletons, scene reload/UI flow), input map `Assets/Settings/PlayerControls.inputactions`.
- Prefabs/resources: `Assets/Prefabs/` (`Player-sport`, camera, canvas, GameManager), `Assets/Assets-prototipo/`, `Assets/Settings/`.

## Working rules (user-requested)
- Plan before touching code; confirm scope/approach first.
- Use Unity CLI for editor/run/test tasks (`unity ...` / `unity command ...`), not ad-hoc manual flows. Check `unity --help` or the `unity-cli` skill when unsure; prefer `--project-path <repo>` when driving an Editor.
- For AI-agent/CLI-to-Editor connection, the project must have `com.unity.pipeline` resolved and the target Editor open; verify with `unity status --project-path <repo>` (state `ready`). If missing, install with `unity pipeline install --project-path <repo>`.
- Ask before running destructive or security-sensitive commands (deletes/cleanup, force operations, credential/auth/publish/install actions with side effects).
- `AGENTS.md` should be tracked. Do not commit generated spec files/configs (e.g. `.kiro/specs/`, other agent-generated local config) unless the user explicitly asks.
- Read `MEMORY.md` for project memory between sessions; it is a concise summary of the current state, decisions, and next steps. Avoid repeating or duplicating information in `AGENTS.md` unless necessary for context.
- Always update `MEMORY.md` with any new decisions, learnings, or next steps. This ensures continuity and clarity for future sessions.
- Always use km/h for speed-related gameplay values/config/UI for readability. Keep internal physics in m/s only when required by Unity/Rigidbody math, but expose/tune/compare speeds in km/h (convert at the boundary).

## Repo conventions / gotchas
- Follow existing C# style in nearby files: Unity MonoBehaviour patterns, PascalCase types/methods, serialized fields in Inspector; comments/strings may be Spanish and existing naming/typos (`Loose`, etc.) exist—don't churn/rename behavior casually.
- Speed-related gameplay values/config/UI should use **km/h** as the primary unit (not m/s) for readability. Keep internal physics in m/s only when required by Unity/Rigidbody math, but expose/tune/compare speeds in km/h (convert at the boundary).
- Build Settings (`ProjectSettings/EditorBuildSettings.asset`) still reference missing `Assets/Scenes/1.unity` and `2.unity`; fix only when working on build/scene config.
- This is a prototype; many systems are placeholders (e.g. `GameManager`/`UIManager` flow). Verify scene/prefab wiring in Unity before assuming code-only fixes are sufficient.
- There are no repo-defined automated test/lint scripts; validation is usually opening `Control Prototype` and Play Mode / targeted Unity CLI checks.
