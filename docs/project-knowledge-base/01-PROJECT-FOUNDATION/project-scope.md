# Project Scope

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Clarify what is in scope (implemented), partially in scope, and explicitly out of scope in the current `Mynew` repository.

---

## 1. In-Scope Implemented Features

### 1.1 Unity 3D Training Simulation (`Assets/`)
- **Environment & Props:** `WeldingTrainingRoom` in `SampleScene.unity` including walls, floor, ceiling lights, welding bench (`WeldBench_Top`, `Workpiece_Plate`), `WeldingMachine`, `ExtractionHood`, `HoodDuct`, `WeldCurtain_A/B`, `HotWorkPermit_Board`, `FireExitDoor_*`, `FireExitSign`, `GasBottleRack` with Argon/CO2/Acetylene cylinders and safety chains, `FireExtinguisher`, `EmergencyButton`, `EmergencyRedLight`, `ElectricMCBBox`, and `Torch`.
- **Player & Camera:** First-person `Worker` using `CharacterController`, `WorkerController`, Mixamo `X Bot` rig with `Idle`/`Walk`/`Run` Animator states, and `HeadPivot`-mounted `Main Camera`.
- **Interactive Drills:**
  - Scenario 1: Fire outbreak, extinguisher pickup (`E`), spray (`Left Click` / `Space`), suppression progress, and emergency alarm button (`F`).
  - Scenario 2: Acetylene hose detachment, floor nozzle gas plume + 3D hiss, cylinder rack valve shutoff (`E`), plus manual test toggle (`G`).
  - Scenario 3: MCB electrical arc sparks, 50Hz mains hum, fault LED pulsing, and main breaker isolation/reset (`E`).
- **HUD & Progression:** Top-left objective checklist (`ScenarioProgressionManager`), bottom-center interaction prompt (`FireAlarmPromptUI`), bottom-center movie subtitles and top-right mic indicator (`VoiceHUDController`), plus `R` drill reset.
- **Editor Automation:** `WeldingTrainingAutoBuild` and 12 specialized builder/importer scripts under `Assets/Editor/`.

### 1.2 Offline Voice Safety Trainer (`voice-safety-trainer/`)
- **Active Unity Bridge (`voice_unity_bridge.py`):** Bidirectional UDP JSON bridge on `127.0.0.1:5005/5006`, `faster-whisper` (`tiny.en`, `int8`), 3-stage noise/hallucination filtering, 9 safety rule categories (`EMERGENCY_RULES`), and `piper-tts` (`en_US-lessac-medium`).
- **Standalone / Prototype Modes:** `assistant.py` (Whisper + Ollama `llama3.2:1b` + Piper), `training.py` (Unity-triggered Whisper + Ollama evaluator), `live.py` (console Whisper + Ollama), `test_tts.py` (Piper sanity check).

---

## 2. Partially Implemented / Dormant Scope

- **Proximity Dwell Ignition (`FireProximityTrigger.cs`):** Complete script for 5-second bench proximity fire ignition, but not attached in `SampleScene.unity` because `ScenarioProgressionManager` drives Scenario 1 directly.
- **Third-Person Follow Camera (`WorkerFollowCamera.cs`):** Component exists on `Main Camera` but is disabled (`m_Enabled: 0`) by `FirstPersonCameraSetup`.
- **Procedural Walk Fallback (`WorkerProceduralWalk.cs`):** Component exists on `Worker_XBot`, automatically stands down because `PlayerAnimator.controller` has clips assigned.
- **XR/VR Input Hooks:** `EmergencyButtonPress.cs` contains `XRController` button polling inside `InteractPressedThisFrame()`, which is not called by `Update()`, and `XRSettings.asset` has VR disabled; no XR Interaction Toolkit package is installed in `Packages/manifest.json`.
- **PlayMode Test Suite:** `WeldingTraining.PlayModeTests.csproj` references `Assets/Tests/PlayMode/FireProximityTriggerTests.cs`, which is missing from the repository.

---

## 3. Out of Scope (Not Implemented)

- Multi-user networking / multiplayer synchronization (despite `MultiplayerManager.asset` being a default Unity ProjectSettings file).
- Persistent database, user authentication, LMS/SCORM score export, or trainee login accounts.
- Actual welding arc physics, weld bead deposition, or workpiece thermal cutting simulation.
- Cloud AI APIs (OpenAI, Gemini cloud, AWS, Azure) — all inference is local.
- Automated CI/CD pipelines (no `.github/workflows/` directory exists).

---

## 4. Source-Code References

- `Packages/manifest.json`
- `Assets/Scenes/SampleScene.unity`
- `Assets/Scripts/*.cs`
- `voice-safety-trainer/*.py`

---

## 5. Related Documents

- [Project Boundaries](./project-boundaries.md)
- [Project Features Inventory](./project-features-inventory.md)
- [Future Enhancements and Roadmap](../11-MAINTENANCE-AND-OPERATIONS/future-enhancements-and-roadmap.md)
