# Problem Statement

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Articulate the real-world safety training and technical integration problems that `Mynew` addresses.

---

## 1. Domain & Safety Training Problem

Welding and hot-work environments expose workers—especially trainees and newly onboarded operators—to simultaneous, rapidly escalating hazards:

1. **Fire Ignition Near Compressed Gases:** Sparks or prolonged hot work at a welding bench can ignite nearby combustibles or threaten pressurized gas banks (Argon, CO2, Acetylene). Trainees often hesitate or fail to follow the **PASS** extinguisher sequence (*Pull, Aim, Squeeze, Sweep*) or neglect to trigger/acknowledge emergency alarms.
2. **Pressurized Fuel Gas Leaks:** A detached or damaged hose on an Acetylene line releases flammable and toxic gas under pressure. Workers must immediately recognize the acoustic/visual hazard and isolate the cylinder handwheel valves rather than continuing hot work.
3. **Electrical Distribution Faults:** 415V 3-phase MCB panels can develop arcing short circuits. Trainees must know not to touch energized metal or use water, and must instead isolate power by tripping the main breaker.

Traditional classroom instruction lacks spatial muscle memory, while physical live-fire or live-gas drills are hazardous, expensive, and difficult to reset between trainees.

---

## 2. Technical & Operational Problems Solved by `Mynew`

| Technical Challenge | How `Mynew` Addresses It | Source Reference |
|---|---|---|
| **Overwhelming Simultaneous Hazards** | `ScenarioProgressionManager` enforces strictly one active emergency at a time, unlocking Scenario 2 only after Scenario 1 completes, and Scenario 3 after Scenario 2. | `Assets/Scripts/ScenarioProgressionManager.cs` |
| **Voice Assistant False Triggers in Noisy Rooms** | `voice_unity_bridge.py` implements a 3-level filter: RMS energy noise gate (`0.015`), Whisper VAD (`threshold=0.55`, `min_speech_duration_ms=350`), and `NOISE_HALLUCINATIONS` blocklist. | `voice-safety-trainer/voice_unity_bridge.py` |
| **Camera Jitter & Head-Bone Fighting in 1st Person** | `FirstPersonCameraSetup` parks `Main Camera` on a dedicated `HeadPivot` empty at `1.66 m` rather than the animated `mixamorig:Head` bone, and disables `WorkerFollowCamera`. | `Assets/Editor/WeldingTraining/FirstPersonCameraSetup.cs` |
| **Missing External Sound Effects / Hose Assets** | Runtime scripts procedurally synthesize 3D audio clips (hiss, arc snap, 50Hz mains hum, breaker clack) and Catmull-Rom swept hose meshes (`TubeMeshFactory`). | `Assets/Scripts/ElectricMCBBox.cs`, `TubeMeshFactory.cs`, `HoseRig.cs` |
| **Offline Air-Gapped Execution** | All speech recognition (`faster-whisper`) and synthesis (`piper-tts`) run locally on CPU without cloud API keys. | `voice-safety-trainer/voice_unity_bridge.py` |

---

## 3. Source-Code References

- `Assets/Scripts/ScenarioProgressionManager.cs` (Lines 15–24, 113–242)
- `voice-safety-trainer/voice_unity_bridge.py` (Lines 23–32, 220–265)
- `Assets/Editor/WeldingTraining/FirstPersonCameraSetup.cs` (Lines 9–21)
- `Assets/Scripts/TubeMeshFactory.cs`, `Assets/Scripts/HoseRig.cs`

---

## 4. Related Documents

- [Project Overview](./project-overview.md)
- [Project Objectives](./project-objectives.md)
- [Project Scope](./project-scope.md)
