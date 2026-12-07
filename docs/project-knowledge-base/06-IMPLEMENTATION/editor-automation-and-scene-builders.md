# Editor Automation and Scene Builders

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document all 14 Unity Editor scripts under `Assets/Editor/`, their automatic execution hooks, menu commands, and idempotency guarantees.

---

## 1. Automated Build Pipeline (`WeldingTrainingAutoBuild.cs`)

`WeldingTrainingAutoBuild` uses `[InitializeOnLoad]` to execute once per Editor session (`SessionState` key `"WeldingTraining.AutoBuild.Handled.v4"`) after script compilation finishes, provided the Editor is not entering Play mode and the active scene is `"SampleScene"`.

```mermaid
flowchart TD
    Reload["Unity Domain Reload / Compile"] --> Hook["[InitializeOnLoad] WeldingTrainingAutoBuild"]
    Hook --> Check{"SessionKey handled<br/>or Playing?"}
    Check -->|Yes| Skip["Skip Auto-Run"]
    Check -->|No| Refresh["AssetDatabase.Refresh(ForceSynchronousImport)"]
    Refresh --> S1["1. XBotWorkerSetup.Apply()"]
    S1 --> S2["2. GasCylinderBuilder.Build()"]
    S2 --> S3["3. FirstPersonCameraSetup.Apply()"]
    S3 --> S4["4. FireExtinguisherBuilder.Build()"]
    S4 --> S5["5. FireEmergencyBuilder.Build()"]
    S5 --> S6["6. ElectricMCBBoxBuilder.Build()"]
    S6 --> S7["7. VoiceHUDSetup.Build()"]
    S7 --> S8["8. GasLeakSetup.Build()"]
    S8 --> S9["9. ScenarioProgressionSetup.Build()"]
    S9 --> Save["Save SampleScene.unity + Write Temp/welding_build_log.txt"]
```

Additionally, nested class `AnimationImportWatcher` (`[InitializeOnLoad]`) subscribes to `EditorApplication.projectChanged` and runs `MixamoAnimationImporter.ConfigureAll()` whenever new FBX clips appear in `Assets/Characters/Animations`.

---

## 2. Complete Unity Editor Menu Reference (`Tools/`)

| Menu Path | Class.Method | Mode | Purpose |
|---|---|---|---|
| `Tools/Setup Fire Alarm Prompt` | `FireAlarmPromptSetup.Setup` | Edit | Creates/wires `FireAlarmPromptCanvas`, `PromptText`, and `FireAlarmPromptUI`. |
| `Tools/Welding Training/Apply X Bot Worker (1)` | `XBotWorkerSetup.Apply` | Edit | Replaces primitive worker parts with normalized `X Bot.fbx` rig + attaches `Torch` & `WeldingHelmet`. |
| `Tools/Welding Training/Build Detailed Gas Cylinders (2)` | `GasCylinderBuilder.Build` | Edit | Builds 3 cylinders, safety rail, chains, and 3 `HoseRig`s. |
| `Tools/Welding Training/Remove Detailed Gas Cylinders` | `GasCylinderBuilder.Remove` | Edit | Destroys `GasCylinders_Safety` and `GasCylinders_Hoses` while leaving bottle bodies. |
| `Tools/Welding Training/Re-run Build Now` | `WeldingTrainingAutoBuild.ReRunNow` | Edit | Runs the full 9-step build pipeline manually and saves `SampleScene`. |
| `Tools/Welding Training/Arm Auto-Build (next reload)` | `WeldingTrainingAutoBuild.ArmAutoBuild` | Edit | Clears `SessionState` flag so auto-build runs on next domain reload. |
| `Tools/Welding Training/Setup Voice HUD` | `VoiceHUDSetup.Build` | Edit | Attaches `VoiceHUDController` to `FireAlarmPromptCanvas` (or `VoiceHUD_Manager`). |
| `Tools/Welding Training/Setup Gas Leak Scenario` | `GasLeakSetup.Build` | Edit | Attaches `GasLeakScenario` to `WeldingTrainingRoom` (or `GasBottleRack`/`GasLeak_Manager`). |
| `Tools/Welding Training/Setup Scenario Progression Manager` | `ScenarioProgressionSetup.Build` | Edit | Attaches `ScenarioProgressionManager` to `WeldingTrainingRoom`. |
| `Tools/Welding Training/Build Player Animator` | `PlayerAnimatorBuilder.BuildMenu` | Edit | Rebuilds `PlayerAnimator.controller` from `Assets/Characters/Animations` and binds to `Worker_XBot`. |
| `Tools/Welding Training/Configure Animation FBX (Re-import)` | `MixamoAnimationImporter.ConfigureMenu` | Edit | Reconfigures FBX clips to Humanoid `X Bot` avatar + loop + no root bake. |
| `Tools/Welding Training/Apply First-Person Camera` | `FirstPersonCameraSetup.ApplyMenu` | Edit | Parents `Main Camera` to `Worker/HeadPivot` (`1.66 m`), disables `WorkerFollowCamera`. |
| `Tools/Welding Training/Restore Third-Person Camera` | `FirstPersonCameraSetup.RestoreThirdPerson` | Edit | Moves `Main Camera` back to chase offset `(0, 0.84, -3.22)` and re-enables `WorkerFollowCamera`. |
| `Tools/Welding Training/Rebuild Fire Extinguisher` | `FireExtinguisherBuilder.BuildMenu` | Edit | Rebuilds `FireExtinguisher` mesh/hose, seats onto nearest wall, attaches `FireExtinguisherInteraction`. |
| `Tools/Welding Training/Rebuild Electric MCB Box` | `ElectricMCBBoxBuilder.BuildMenu` | Edit | Rebuilds `ElectricMCBBox` assembly and wires `ElectricMCBBox` component. |
| `Tools/Welding Training/Trigger Fire Emergency` | `WeldingTrainingAutoBuild.TriggerFireEmergency` | Play | Calls `FireEmergencySystem.TriggerEmergency()`. |
| `Tools/Welding Training/Reset Fire Emergency` | `WeldingTrainingAutoBuild.ResetFireEmergency` | Play/Edit | Calls `FireEmergencySystem.ResetEmergency()`. |
| `Tools/Welding Training/Trigger Gas Leak` | `WeldingTrainingAutoBuild.TriggerGasLeak` | Play | Calls `GasLeakScenario.TriggerGasLeak()`. |
| `Tools/Welding Training/Reset Gas Leak` | `WeldingTrainingAutoBuild.ResetGasLeak` | Play/Edit | Calls `GasLeakScenario.ResetScenario()`. |
| `Tools/Welding Training/Reset All Drills (Start Scenario 1)` | `ScenarioProgressionSetup.ResetAllDrills` | Play | Calls `ScenarioProgressionManager.ResetAllScenarios()`. |

---

## 3. Related Documents

- [Application Initialization](../04-WORKING-AND-WORKFLOWS/application-initialization.md)
- [Procedural 3D Geometry and Materials](./procedural-3d-geometry-and-materials.md)
- [Maintenance Guide](../11-MAINTENANCE-AND-OPERATIONS/maintenance-guide.md)
