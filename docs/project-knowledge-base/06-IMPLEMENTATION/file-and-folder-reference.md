# File and Folder Reference

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Provide a fast-lookup index of every source file, asset folder, and configuration file in `Mynew`.

---

## 1. Runtime C# Scripts (`Assets/Scripts/`)

| File | Namespace | Purpose |
|---|---|---|
| `Assets/Scripts/ScenarioProgressionManager.cs` | `WeldingTraining` | Sequential 3-drill orchestrator, `R` reset, top-left objective HUD. |
| `Assets/Scripts/VoiceHUDController.cs` | `WeldingTraining` | UDP `5005`/`5006` bridge, movie captions, top-right mic status, `V` mute. |
| `Assets/Scripts/FireAlarmPromptUI.cs` | `WeldingTraining` | Shared bottom-center interaction prompt text controller. |
| `Assets/Scripts/FireEmergencySystem.cs` | `WeldingTraining` | Fire/smoke particles, flickering light, flashing red beacon, alarm audio, button cap state. |
| `Assets/Scripts/FireExtinguisherInteraction.cs` | `WeldingTraining` | Extinguisher pickup (`E`), viewmodel attachment, spray particles/audio, fire suppression. |
| `Assets/Scripts/EmergencyButtonPress.cs` | `WeldingTraining` | Range-gated `F` button toggle (+ Editor click) silencing fire alarm. |
| `Assets/Scripts/FireProximityTrigger.cs` | `WeldingTraining` | Bench proximity dwell trigger (`5 s` within `2.5 m`) — unattached in `SampleScene`. |
| `Assets/Scripts/GasLeakScenario.cs` | `WeldingTraining` | Detached acetylene nozzle, white gas jet + 3D hiss, `E` valve shutoff, `G` toggle. |
| `Assets/Scripts/ElectricMCBBox.cs` | `WeldingTraining` | MCB intermittent sparks, 5 synthesized audio clips, fault LED, `E` breaker isolation. |
| `Assets/Scripts/TorchPickup.cs` | `WeldingTraining` | Welding torch pickup/drop (`F`) with `WeldBench_Top`/`WeldingMachine` raycast placement. |
| `Assets/Scripts/WorkerController.cs` | *(Global)* | `CharacterController` locomotion, look yaw/pitch, `Animator` `Speed` feed, cursor lock. |
| `Assets/Scripts/WorkerFollowCamera.cs` | *(Global)* | Third-person orbit camera with SphereCast collision (disabled in `SampleScene`). |
| `Assets/Scripts/WorkerProceduralWalk.cs` | *(Global)* | Procedural limb-swing fallback when `Animator` has no clips. |
| `Assets/Scripts/HoseRig.cs` | *(Global)* | Smoothed frame-rate-capped dynamic Catmull-Rom hose updater. |
| `Assets/Scripts/TubeMeshFactory.cs` | *(Global)* | Static Catmull-Rom spline resampler and parallel-transport swept tube builder. |

---

## 2. Editor C# Scripts (`Assets/Editor/`)

| File | Purpose |
|---|---|
| `Assets/Editor/FireAlarmPromptSetup.cs` | Builds `FireAlarmPromptCanvas` and wires `FireAlarmPromptUI`. |
| `Assets/Editor/WeldingTraining/WeldingTrainingAutoBuild.cs` | `[InitializeOnLoad]` auto-builder, `WeldingTrainingBuildLog`, `AnimationImportWatcher`, test menus. |
| `Assets/Editor/WeldingTraining/XBotWorkerSetup.cs` | Instantiates/normalizes `X Bot.fbx`, attaches torch & helmet, disables primitives. |
| `Assets/Editor/WeldingTraining/GasCylinderBuilder.cs` | Builds 3 cylinders, safety rail, chains, and 3 `HoseRig` hoses. |
| `Assets/Editor/WeldingTraining/FirstPersonCameraSetup.cs` | Parents `Main Camera` to `HeadPivot` (`1.66 m`), disables `WorkerFollowCamera`, or restores 3rd-person. |
| `Assets/Editor/WeldingTraining/FireExtinguisherBuilder.cs` | Builds CO2/foam extinguisher + hose mesh, seats on wall, attaches interaction script. |
| `Assets/Editor/WeldingTraining/FireEmergencyBuilder.cs` | Builds `FireEmergency`, `EmergencyButton`, `EmergencyRedLight`, wires `FireEmergencySystem`. |
| `Assets/Editor/WeldingTraining/ElectricMCBBoxBuilder.cs` | Builds 415V MCB cabinet, door, conduits, breakers, spark system, wires `ElectricMCBBox`. |
| `Assets/Editor/WeldingTraining/MixamoAnimationImporter.cs` | Configures Humanoid Avatar & looping on Mixamo animation FBXs. |
| `Assets/Editor/WeldingTraining/PlayerAnimatorBuilder.cs` | Builds `Assets/Animations/PlayerAnimator.controller` and binds to `Worker_XBot`. |
| `Assets/Editor/WeldingTraining/VoiceHUDSetup.cs` | Attaches `VoiceHUDController` to `FireAlarmPromptCanvas`. |
| `Assets/Editor/WeldingTraining/GasLeakSetup.cs` | Attaches `GasLeakScenario` to `WeldingTrainingRoom`. |
| `Assets/Editor/WeldingTraining/ScenarioProgressionSetup.cs` | Attaches `ScenarioProgressionManager` and adds `Reset All Drills` menu. |
| `Assets/Editor/WeldingTraining/WeldingMatUtil.cs` | Shared URP Lit material creator/updater in `Assets/Materials/WeldingTraining/`. |

---

## 3. Python & Asset Utility Files

| File | Purpose |
|---|---|
| `voice-safety-trainer/voice_unity_bridge.py` | Active UDP voice recognition + rule matcher + Piper TTS bridge. |
| `voice-safety-trainer/assistant.py` | Standalone Whisper + Ollama + Piper construction safety assistant. |
| `voice-safety-trainer/training.py` | Legacy UDP scenario evaluator + Ollama coach. |
| `voice-safety-trainer/live.py` | Minimal console Whisper + Ollama prototype. |
| `voice-safety-trainer/test_tts.py` | Piper TTS standalone test. |
| `voice-safety-trainer/run_voice_bridge.bat` | Windows launcher for `voice_unity_bridge.py`. |
| `voice-safety-trainer/requirements.txt` | Python pip package list. |
| `voice-safety-trainer/README.md` | Original standalone trainer readme. |
| `voice-safety-trainer/VOICE_INTEGRATION_GUIDE.md` | Unity voice integration overview. |
| `Assets/Audio/make_alarm.py` | Stdlib generator script for `Assets/Audio/emergency_alarm.wav`. |

---

## 4. Related Documents

- [Project Directory Structure](../03-SYSTEM-ARCHITECTURE/project-directory-structure.md)
- [Source Code Reference](../12-REFERENCE-AND-APPENDICES/source-code-reference.md)
