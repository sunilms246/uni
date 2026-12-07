# Architecture Components

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Catalog every runtime, editor, and Python architectural component, its host GameObject or entry point, and its responsibilities.

---

## 1. Unity Runtime Components (`Assembly-CSharp`)

| Component | Namespace | Scene Host (`SampleScene.unity`) | Core Responsibility |
|---|---|---|---|
| `ScenarioProgressionManager` | `WeldingTraining` | `WeldingTrainingRoom` | Singleton state machine (`fireOutbreakState`, `gasLeakageState`, `electricalHazardState`), `TopLeftObjectivesPanel` UI, `R` reset, Voice AI broadcasts. |
| `VoiceHUDController` | `WeldingTraining` | `FireAlarmPromptCanvas` | UDP client/server (`5005`/`5006`), `ConcurrentQueue<string>`, `MovieSubtitleCanvas` UI, `V` mute toggle. |
| `FireAlarmPromptUI` | `WeldingTraining` | `FireAlarmPromptCanvas` | Singleton center-bottom prompt text (`PromptText`) shared by interaction scripts. |
| `FireEmergencySystem` | `WeldingTraining` | `FireEmergency_System` | Controls `FireEffect`, `SmokeEffect`, `FireLight` flicker, `EmergencyRedLight` flash coroutine, `EmergencyButton/Cap` pose, and alarm `AudioSource`. |
| `EmergencyButtonPress` | `WeldingTraining` | `EmergencyButton` | Range-gated `F` press (and `#if UNITY_EDITOR` click) toggling off `FireEmergencySystem`. |
| `FireExtinguisherInteraction` | `WeldingTraining` | `FireExtinguisher` | Proximity pickup (`E`), viewmodel attachment to `HeadPivot`, procedural spray particles + hiss audio, cone/distance suppression math. |
| `FireProximityTrigger` | `WeldingTraining` | *(Not attached in scene)* | Optional `5 s` bench proximity dwell trigger for fire ignition. |
| `GasLeakScenario` | `WeldingTraining` | `WeldingTrainingRoom` | Detached floor nozzle (`DetachedHoseNozzle`), white gas plume + 3D hiss audio, `HoseRig` end swapping, rack valve shutoff (`E`), `G` test toggle. |
| `ElectricMCBBox` | `WeldingTraining` | `ElectricMCBBox` | 3-type random electrical spark/smoke/light routines, 5 procedural audio clips, pulsing red/steady green fault LED, `E` breaker trip/reset. |
| `TorchPickup` | `WeldingTraining` | `Worker` | Torch attachment to `mixamorig:RightHand` (`F`), raycast placement onto `WeldBench_Top`/`WeldingMachine`/floor, fallback ignition timer when no progression manager exists. |
| `WorkerController` | *(Global)* | `Worker` | `CharacterController` movement, mouse/gamepad look with `HeadPivot`, `Animator` `Speed` driving, cursor lock. |
| `WorkerFollowCamera` | *(Global)* | `Main Camera` (`m_Enabled: 0`) | Disabled third-person orbit camera with SphereCast occlusion avoidance. |
| `WorkerProceduralWalk` | *(Global)* | `Worker_XBot` (instantiated rig) | Procedural limb swing fallback; disables itself when `PlayerAnimator.controller` has clips. |
| `HoseRig` | *(Global)* | `GasBottle_*_Hose` (3 objects) | Frame-rate-independent smoothed Catmull-Rom hose mesh updater in `LateUpdate()`. |
| `TubeMeshFactory` | *(Global)* | *(Static utility)* | Parallel-transport swept cylindrical mesh generator and Catmull-Rom resampler. |

---

## 2. Unity Editor Components (`Assembly-CSharp-Editor`)

| Component | Namespace | Trigger / Menu Path | Responsibility |
|---|---|---|---|
| `WeldingTrainingAutoBuild` | `WeldingTraining.EditorTools` | `[InitializeOnLoad]` + `Tools/Welding Training/Re-run Build Now` | Orchestrates all 9 scene builders + `AnimationImportWatcher`. |
| `XBotWorkerSetup` | `WeldingTraining.EditorTools` | `Tools/Welding Training/Apply X Bot Worker (1)` | Imports `X Bot.fbx`, normalizes height to `1.8 m`, assigns materials, attaches torch/helmet, disables primitives. |
| `GasCylinderBuilder` | `WeldingTraining.EditorTools` | `Tools/Welding Training/Build Detailed Gas Cylinders (2)` | Builds Argon, CO2, Acetylene cylinders, safety rail, chains, and 3 `HoseRig` hoses. |
| `FirstPersonCameraSetup` | `WeldingTraining.EditorTools` | `Tools/Welding Training/Apply First-Person Camera` | Creates `HeadPivot` at `Y=1.66 m`, parents `Main Camera`, sets `nearClip=0.02`, disables `WorkerFollowCamera`. |
| `FireExtinguisherBuilder` | `WeldingTraining.EditorTools` | `Tools/Welding Training/Rebuild Fire Extinguisher` | Builds multi-part CO2/foam extinguisher mesh + Catmull-Rom hose, seats against nearest wall, attaches `FireExtinguisherInteraction`. |
| `FireEmergencyBuilder` | `WeldingTraining.EditorTools` | Called by `WeldingTrainingAutoBuild` | Builds `FireAnchor`, `FireEffect`, `SmokeEffect`, `FireLight`, `EmergencyButton`, `EmergencyRedLight`, and wires `FireEmergencySystem`. |
| `ElectricMCBBoxBuilder` | `WeldingTraining.EditorTools` | `Tools/Welding Training/Rebuild Electric MCB Box` | Builds 415V MCB cabinet, open door, conduits, 6 breakers, fault spot, LEDs, particles, and wires `ElectricMCBBox`. |
| `MixamoAnimationImporter` | `WeldingTraining.EditorTools` | `Tools/Welding Training/Configure Animation FBX (Re-import)` | Sets Humanoid Avatar from `X Bot.fbx`, enables loop, clears root bake, triggers `PlayerAnimatorBuilder`. |
| `PlayerAnimatorBuilder` | `WeldingTraining.EditorTools` | `Tools/Welding Training/Build Player Animator` | Generates `PlayerAnimator.controller` (`Idle`, `Walk`, `Run`, `Speed` parameter). |
| `VoiceHUDSetup` / `GasLeakSetup` / `ScenarioProgressionSetup` / `FireAlarmPromptSetup` | Mixed | `Tools/Welding Training/*` & `Tools/Setup Fire Alarm Prompt` | Attaches runtime manager/HUD components and creates `FireAlarmPromptCanvas`. |
| `WeldingMatUtil` | `WeldingTraining.EditorTools` | *(Static utility)* | Creates/updates URP Lit `.mat` assets in `Assets/Materials/WeldingTraining/`. |

---

## 3. Python Voice Components (`voice-safety-trainer/`)

| File | Role | Status |
|---|---|---|
| `voice_unity_bridge.py` | Production UDP STT/TTS bridge (`faster-whisper` + `EMERGENCY_RULES` + `piper-tts`) | `VERIFIED` (Active via `run_voice_bridge.bat`) |
| `assistant.py` | Standalone loop (`faster-whisper` + `HAZARDS` + `ollama` `llama3.2:1b` + `piper-tts`) | `VERIFIED` (Standalone) |
| `training.py` | Legacy UDP scenario evaluator (`SCENARIOS` + `ollama` coaching + `piper-tts`) | `VERIFIED` (Legacy/Standalone) |
| `live.py` | Minimal console STT + `ollama` prototype (no TTS) | `VERIFIED` (Prototype) |
| `test_tts.py` | Standalone `piper-tts` audio verification script | `VERIFIED` (Utility) |

---

## 4. Related Documents

- [System Architecture](./system-architecture.md)
- [Module Architecture](./module-architecture.md)
- [File and Folder Reference](../06-IMPLEMENTATION/file-and-folder-reference.md)
