# Functional Requirements

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Specify the functional requirements realized by the `Mynew` Unity simulation and `voice-safety-trainer` Python bridge, traced directly to source code.

---

## 1. Simulation & Training Drill Requirements

| Req ID | Requirement Description | Source Verification | Status |
|---|---|---|---|
| **FR-01** | **Automatic Drill Startup:** The system shall automatically initialize and launch Scenario 1 (Fire Outbreak) `2.0 s` (`initialDrillDelay`) after scene load. | `ScenarioProgressionManager.cs` (`EnsureAutoRuntimeInstance`, `StartInitialDrillDelayed`) | `VERIFIED` |
| **FR-02** | **Strict Single-Hazard Sequential Progression:** Only one emergency drill shall be active at a time (`Fire Outbreak` → `Gas Leakage` → `Electrical Hazard`), with a `4.0 s` (`delayBetweenDrills`) transition delay between drills. | `ScenarioProgressionManager.cs` (`TransitionToScenario2`, `TransitionToScenario3`) | `VERIFIED` |
| **FR-03** | **Objective Tracking HUD:** The system shall render a borderless top-left objective checklist displaying `[PENDING]`, pulsing `[IN PROGRESS]`, and green `✔ [COMPLETED]` states plus a `progress (X / 3)` or completion banner. | `ScenarioProgressionManager.cs` (`EnsureObjectiveHUD`, `UpdateObjectiveUI`) | `VERIFIED` |
| **FR-04** | **Full Drill Reset:** Pressing `R` during Play mode (or invoking `ScenarioProgressionManager.ResetAllScenarios()`) shall reset fire, extinguisher, gas leak, and MCB states to dormant and restart Scenario 1 after `initialDrillDelay`. | `ScenarioProgressionManager.cs` (`Update`, `ResetAllScenarios`) | `VERIFIED` |
| **FR-05** | **First-Person Navigation & Animation:** The trainee shall move (`WASD` / Left Stick), sprint (`Left Shift` / Stick Click), jump (`Space` / South Button), and look (`Mouse` / Right Stick) with `WorkerController` driving `Animator` parameter `Speed`. | `WorkerController.cs`, `PlayerAnimatorBuilder.cs` | `VERIFIED` |
| **FR-06** | **Welding Torch Handling:** The trainee shall pick up (`F`) the torch within range (`2.0 m` in `SampleScene.unity`), attach it to `mixamorig:RightHand`, and put it down (`F`) onto `WeldBench_Top`, `WeldingMachine`, or the floor. | `TorchPickup.cs` | `VERIFIED` |
| **FR-07** | **Fire Emergency Activation & Alarm:** Scenario 1 shall activate flame/smoke particle systems, flickering orange point light, flashing red beacon (`1.0 Hz`, `0.45` duty cycle), pressed emergency button cap, and looping `emergency_alarm.wav`. | `FireEmergencySystem.cs` | `VERIFIED` |
| **FR-08** | **Fire Extinguisher PASS Usage:** The trainee shall pick up the extinguisher (`E` within `2.5 m`), auto-drop any held torch, spray particles + procedural hiss (`Left Click` / `Space`), and extinguish the fire when aiming within cone/distance (`extinguishDuration = 2.2 s` in `SampleScene.unity`, completing at `0.88` progress). | `FireExtinguisherInteraction.cs` | `VERIFIED` |
| **FR-09** | **Emergency Button Silence Toggle:** Pressing `F` within `3.0 m` of `EmergencyButton` while fire is active shall reset `FireEmergencySystem` and silence the alarm. | `EmergencyButtonPress.cs` | `VERIFIED` |
| **FR-10** | **Gas Leak Detachment & Shutoff:** Scenario 2 (or `G` key) shall re-target `GasBottle_Acetylene_Hose` to a floor `DetachedHoseNozzle`, emit a white vapor jet + 3D hiss, and allow the trainee to isolate valves (`E` within `2.4 m` of `GasBottleRack`), rotating `Handwheel` by `90°` Y. | `GasLeakScenario.cs` | `VERIFIED` |
| **FR-11** | **Electrical MCB Arc & Isolation:** Scenario 3 shall activate 50Hz mains hum, pulsing red fault LED, and random 3-variant spark/smoke/arc-light discharges (`2.2 s–5.8 s` intervals); pressing `E` within `2.2 m` (and `75°` look angle) shall trip handles down, turn LED green, and complete Scenario 3. | `ElectricMCBBox.cs` | `VERIFIED` |

---

## 2. Voice Assistant & HUD Requirements

| Req ID | Requirement Description | Source Verification | Status |
|---|---|---|---|
| **FR-12** | **Voice HUD & Movie Captions:** `VoiceHUDController` shall display borderless bottom-center subtitles (`You:` in Cyan `#00E5FF` for `5.0 s`; `Safety AI:` in Gold `#FFD700` for `7.5 s`) and a top-right mic status indicator. | `VoiceHUDController.cs` | `VERIFIED` |
| **FR-13** | **Microphone Mute Toggle:** Pressing `V` in Unity shall toggle mute state and transmit `{"type": "toggle_mute"}` to Python on UDP `5005`. | `VoiceHUDController.cs`, `voice_unity_bridge.py` | `VERIFIED` |
| **FR-14** | **Bidirectional UDP Messaging:** Unity and Python shall exchange UTF-8 JSON packets over `127.0.0.1:5005` (Unity → Python) and `127.0.0.1:5006` (Python → Unity). | `VoiceHUDController.cs`, `voice_unity_bridge.py` | `VERIFIED` |
| **FR-15** | **Offline STT & Noise Rejection:** `voice_unity_bridge.py` shall capture `16 kHz` mono audio in `2.5 s` chunks, gate below `RMS 0.015`, transcribe with `faster-whisper` (`tiny.en`, `int8`, VAD enabled), and filter `NOISE_HALLUCINATIONS`. | `voice_unity_bridge.py` | `VERIFIED` |
| **FR-16** | **Safety Intent Matching & TTS:** Matched safety keywords in `EMERGENCY_RULES` (or incoming `speak` commands from Unity) shall be synthesized via `piper` (`en_US-lessac-medium`) and played via `sounddevice`, while broadcasting `system_caption` and `status` packets. | `voice_unity_bridge.py` | `VERIFIED` |
| **FR-17** | **Standalone LLM Coaching (Optional Mode):** `assistant.py` and `training.py` shall provide Ollama (`llama3.2:1b`) safety tips and scored evaluation when invoked manually outside the main bridge. | `assistant.py`, `training.py` | `VERIFIED` (standalone) |

---

## 3. Related Documents

- [Non-Functional Requirements](./non-functional-requirements.md)
- [Use Cases](./use-cases.md)
- [Project Features Inventory](../01-PROJECT-FOUNDATION/project-features-inventory.md)
