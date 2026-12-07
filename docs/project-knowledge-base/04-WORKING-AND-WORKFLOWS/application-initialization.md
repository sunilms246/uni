# Application Initialization

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Trace the exact startup sequence of both the Unity Editor/Runtime client and the Python Voice Bridge from entry point to ready state.

---

## 1. Unity Editor Initialization (`WeldingTrainingAutoBuild`)

When the project opens in Unity Editor (`6000.6.2f1`) or scripts recompile:
1. `[InitializeOnLoad]` triggers static constructor `WeldingTrainingAutoBuild()` (`Assets/Editor/WeldingTraining/WeldingTrainingAutoBuild.cs` L55), queuing `TryAutoRun` on `EditorApplication.delayCall`.
2. `AnimationImportWatcher` (`L235`) subscribes to `EditorApplication.projectChanged` and runs `MixamoAnimationImporter.ConfigureAll()` for `Assets/Characters/Animations/`.
3. `TryAutoRun()` checks `SessionState.GetBool("WeldingTraining.AutoBuild.Handled.v4")`. If unhandled and not compiling/updating/playing, it sets the session flag, refreshes `AssetDatabase`, and calls `Run(false)` on `SampleScene`:
   - `XBotWorkerSetup.Apply()`
   - `GasCylinderBuilder.Build()`
   - `FirstPersonCameraSetup.Apply()`
   - `FireExtinguisherBuilder.Build()`
   - `FireEmergencyBuilder.Build()`
   - `ElectricMCBBoxBuilder.Build()`
   - `VoiceHUDSetup.Build()`
   - `GasLeakSetup.Build()`
   - `ScenarioProgressionSetup.Build()`
   - Marks and saves `SampleScene.unity`, logging progress to `Temp/welding_build_log.txt`.

---

## 2. Unity Runtime Initialization (`SampleScene.unity` Play Startup)

Once `SampleScene.unity` loads at runtime:

### Step 1: `Awake()` Phase (Pre-Start Initialization)
- `ScenarioProgressionManager.Awake()`: Sets `Instance = this` (destroying duplicate script if any).
- `VoiceHUDController.Awake()`: Sets `Instance = this`, calls `CleanOldUI()` (destroying legacy `VoiceStatusBar`, `PlayerCaptionCard`, `SystemCaptionCard`, `VoiceSafetyHUD_Canvas`), and calls `EnsureMovieSubtitleHUD()` creating `MovieSubtitleCanvas` (sortingOrder `100`), `VoiceStatusText`, `SubtitleContainer`, `PlayerSubtitleText`, and `SystemSubtitleText`.
- `FireAlarmPromptUI.Awake()`: Sets `Instance = this`, resolves `promptText` in children, calls `HidePrompt()`.
- `FireEmergencySystem.Awake()`: Sets `Instance = this`, captures beacon lens base color, resolves `fireLightBaseIntensity` (`3.2f` fallback) and `redBaseIntensity` (`4.5f` fallback).
- `FireEmergencySystem.OnEnable()`: Captures `buttonRestY`, applies `startActive` (`false` in `SampleScene.unity`) via `ApplyVisualState(false)`.
- `FireExtinguisherInteraction.Awake()`: Removes legacy 3D label children, records `_homePosition`/`_homeRotation`/`_homeParent`/`_homeScale`, resolves `Worker`, `HeadPivot`, `Camera.main`, `FireEmergencySystem`, and calls `EnsureSprayEffects()` (creating `SprayOrigin` + procedural hiss `AudioClip`).
- `ElectricMCBBox.Awake()`: Sets `Instance = this`, runs `EnsureReferences()`, `GenerateAudioClips()` (5 procedural clips), `SetupAudioSources()`, and `ResetTimer()`.
- `GasLeakScenario.Awake()`: Sets `Instance = this`, randomizes `_leakTriggerDelay` (`12s–24s`, unused when driven by progression manager).
- `TorchPickup.Awake()`: Finds `mixamorig:RightHand` and `Torch`, attaches `Rigidbody` if collider exists.
- `WorkerController.Awake()`: Caches `CharacterController`, `HeadPivot`, initial `_yaw`, validates `Animator` `"Speed"` parameter, locks & hides cursor (`CursorLockMode.Locked`).
- `WorkerProceduralWalk.Awake()`: Checks `HasAnimatorMotion()`. Because `PlayerAnimator.controller` has clips (`Idle`, `Walk`, `Run`), sets `Enabled = false` and stands down.
- `HoseRig.Awake()` & `OnEnable()`: Creates/updates Catmull-Rom tube meshes on all 3 hoses (`Argon`, `CO2`, `Acetylene`).

### Step 2: `[RuntimeInitializeOnLoadMethod(AfterSceneLoad)]`
- `ScenarioProgressionManager.EnsureAutoRuntimeInstance()` and `GasLeakScenario.EnsureAutoRuntimeInstance()` verify components exist in the scene; if missing, they auto-attach to `WeldingTrainingRoom` (or a new host GameObject).

### Step 3: `Start()` Phase (Network, Audio & Initial Drill Arming)
- `VoiceHUDController.Start()`: Binds `UdpClient(5006)`, spawns background `ReceiveThreadLoop`, sends `{"type": "ping"}` to `127.0.0.1:5005`.
- `ScenarioProgressionManager.Start()`: Calls `EnsureObjectiveHUD()` (reusing `MovieSubtitleCanvas` to parent `TopLeftObjectivesPanel`) and starts `StartInitialDrillDelayed()` (`2.0 s` wait before Scenario 1).
- `ElectricMCBBox.Start()`: Assigns `_mainsHumClip` to `ambientHumAudio` (stopped until Scenario 3), disables `sparkLight`.
- `GasLeakScenario.Start()`: Calls `InitializeScenario()`, creating inactive `DetachedHoseNozzle`, `WhitePressurizedGasJet` particle system, and synthesized 3D hiss `AudioSource`.
- `TorchPickup.Start()`: Places `Torch` at `restingPosition` on the workbench (`Collider.enabled = false`, `isKinematic = true`).

---

## 3. Python Voice Bridge Initialization (`voice_unity_bridge.py`)

1. Module-level socket creation (`voice_unity_bridge.py` L76–81): Creates `SOCK_DGRAM` UDP socket with `SO_REUSEADDR` and binds `("0.0.0.0", 5005)`.
2. `main()` (L179):
   - Prints banner and port info.
   - Loads `WhisperModel("tiny.en", device="cpu", compute_type="int8")`.
   - Starts daemon thread `listen_unity_commands()`.
   - Sends `{"type": "status", "state": "listening"}` to `127.0.0.1:5006`.
   - Speaks startup prompt (`"Emergency Voice System online..."`) via Piper TTS.
   - Opens `sd.InputStream(device=None, samplerate=16000, channels=1, dtype="float32", callback=mic_callback)` and enters continuous audio chunk loop.

---

## 4. Source-Code References

- `Assets/Editor/WeldingTraining/WeldingTrainingAutoBuild.cs`
- `Assets/Scripts/ScenarioProgressionManager.cs` (L50–82)
- `Assets/Scripts/VoiceHUDController.cs` (L58–69, L137–151)
- `voice-safety-trainer/voice_unity_bridge.py` (L76–81, L179–205)

---

## 5. Related Documents

- [Complete Project Working](./complete-project-working.md)
- [Editor Automation and Scene Builders](../06-IMPLEMENTATION/editor-automation-and-scene-builders.md)
- [Running the Project](../10-INSTALLATION-AND-DEPLOYMENT/running-the-project.md)
