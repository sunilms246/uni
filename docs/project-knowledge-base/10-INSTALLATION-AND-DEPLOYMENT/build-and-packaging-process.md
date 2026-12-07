# Build and Packaging Process

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document both the in-Editor scene build automation (`WeldingTrainingAutoBuild`) and standard Unity standalone player build considerations.

---

## 1. Unity Editor Scene Build Process (`WeldingTrainingAutoBuild`)

Before entering Play mode or building a standalone `.exe`, the `SampleScene.unity` scene is assembled by `Assets/Editor/WeldingTraining/WeldingTrainingAutoBuild.cs`:
1. Triggered automatically once per Editor session via `[InitializeOnLoad]`, or manually via **`Tools > Welding Training > Re-run Build Now`**.
2. Executes 9 idempotent builders in strict order (`XBotWorkerSetup` → `GasCylinderBuilder` → `FirstPersonCameraSetup` → `FireExtinguisherBuilder` → `FireEmergencyBuilder` → `ElectricMCBBoxBuilder` → `VoiceHUDSetup` → `GasLeakSetup` → `ScenarioProgressionSetup`).
3. Saves `Assets/Scenes/SampleScene.unity` and writes diagnostics to `Temp/welding_build_log.txt`.

---

## 2. Standalone Windows Build Configuration

Verified in `ProjectSettings/EditorBuildSettings.asset`, `ProjectSettings/ProjectSettings.asset`, and `WeldingTraining.PlayModeTests.csproj`:
- **Included Scene:** `Assets/Scenes/SampleScene.unity` (`enabled: 1`).
- **Target Platform:** `StandaloneWindows64` (`productName: Mynew`, `bundleVersion: 0.1.0`, `defaultScreenWidth: 1024`, `defaultScreenHeight: 768`).
- **Build Stripping:** `#if UNITY_EDITOR` blocks in `EmergencyButtonPress.cs` (L92, L265) and `FireProximityTrigger.cs` (L173), plus all scripts in `Assets/Editor/`, are excluded from player builds.
- **Note on Voice Bridge Packaging:** Unity's **File > Build Settings > Build** compiles only the C# client (`Mynew.exe`). The `voice-safety-trainer/` Python environment, `venv/`, and `voices/en_US-lessac-medium.onnx` are **not** automatically bundled into the Unity build output and must be distributed/launched separately alongside the executable.

---

## 3. Related Documents

- [Editor Automation and Scene Builders](../06-IMPLEMENTATION/editor-automation-and-scene-builders.md)
- [Deployment and CI/CD Status](./deployment-and-ci-cd-status.md)
- [System Requirements](./system-requirements.md)
