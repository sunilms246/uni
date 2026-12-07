# Project Objectives

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document the main and specific technical/training objectives verified in the `Mynew` codebase.

---

## 1. Main Objective

To provide an interactive, deterministic, offline-capable Unity 3D welding workshop simulator integrated with a real-time Python voice safety assistant that guides trainees step-by-step through three sequential industrial emergency drills: **Fire Outbreak**, **Gas Leakage**, and **Electrical Hazard**.

---

## 2. Specific Objectives (Verified Against Implementation)

| ID | Objective | Implementation Evidence | Status |
|---|---|---|---|
| **OBJ-01** | Build a complete virtual welding workshop with realistic props (workbench, welding machine, extraction hood, curtains, hot-work permit board, fire exit door/sign, gas bottle rack, extinguisher, MCB box). | `Assets/Scenes/SampleScene.unity` + builders in `Assets/Editor/WeldingTraining/` | `VERIFIED` |
| **OBJ-02** | Provide smooth first-person navigation with animated humanoid character (`X Bot`) and interactive welding torch pickup/drop. | `WorkerController.cs`, `XBotWorkerSetup.cs`, `PlayerAnimatorBuilder.cs`, `TorchPickup.cs` | `VERIFIED` |
| **OBJ-03** | Simulate Scenario 1 (Fire Outbreak) with flames, smoke, flickering point light, flashing red beacon, alarm audio, wall emergency button toggle, and PASS extinguisher spray suppression. | `FireEmergencySystem.cs`, `FireExtinguisherInteraction.cs`, `EmergencyButtonPress.cs` | `VERIFIED` |
| **OBJ-04** | Simulate Scenario 2 (Gas Leakage) by detaching the Acetylene hose from the torch inlet onto the floor with pressurized white vapor plume, 3D hiss audio, and cylinder valve shutoff (`E`). | `GasLeakScenario.cs`, `GasCylinderBuilder.cs`, `HoseRig.cs` | `VERIFIED` |
| **OBJ-05** | Simulate Scenario 3 (Electrical Hazard) with 415V MCB box, intermittent multi-mode arc sparks, 50Hz mains hum, pulsing red fault LED, and main breaker isolation (`E` -> green LED). | `ElectricMCBBox.cs`, `ElectricMCBBoxBuilder.cs` | `VERIFIED` |
| **OBJ-06** | Orchestrate drills sequentially (`Pending` → `InProgress` → `Completed`) with a borderless top-left objective HUD and `R` reset hotkey. | `ScenarioProgressionManager.cs` | `VERIFIED` |
| **OBJ-07** | Integrate real-time offline voice STT/TTS over local UDP (`5005`/`5006`) with movie-style bottom subtitles, top-right mic status, and `V` mute toggle. | `VoiceHUDController.cs`, `voice_unity_bridge.py` | `VERIFIED` |
| **OBJ-08** | Support optional LLM-backed voice safety coaching and scenario evaluation using local Ollama (`llama3.2:1b`). | `voice-safety-trainer/assistant.py`, `training.py`, `live.py` | `VERIFIED` (standalone scripts) |
| **OBJ-09** | Support automated PlayMode testing and VR/XR controller inputs where applicable. | `WeldingTraining.PlayModeTests.csproj` (test `.cs` missing), `EmergencyButtonPress.cs` XR input methods | `PARTIALLY VERIFIED` / `IN PROGRESS` |

---

## 3. Source-Code References

- `Assets/Scripts/ScenarioProgressionManager.cs`
- `Assets/Scripts/VoiceHUDController.cs`
- `voice-safety-trainer/voice_unity_bridge.py`
- `voice-safety-trainer/training.py`
- `WeldingTraining.PlayModeTests.csproj`

---

## 4. Related Documents

- [Project Overview](./project-overview.md)
- [Project Scope](./project-scope.md)
- [Project Features Inventory](./project-features-inventory.md)
