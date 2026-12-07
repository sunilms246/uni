# Use Cases

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document all verified system use cases, actors, preconditions, main flows, alternate/error flows, and postconditions.

---

## 1. Use Case Diagram

```mermaid
flowchart LR
    Trainee(["Trainee (Runtime User)"])
    Instructor(["Safety Instructor"])
    VoiceBridge(["Python Voice Bridge"])

    UC1["UC-01: Navigate Workshop & Handle Torch"]
    UC2["UC-02: Complete Scenario 1 (Fire Outbreak)"]
    UC3["UC-03: Silence Emergency Alarm Button"]
    UC4["UC-04: Complete Scenario 2 (Gas Leakage)"]
    UC5["UC-05: Complete Scenario 3 (Electrical Hazard)"]
    UC6["UC-06: Ask Voice AI Safety Question"]
    UC7["UC-07: Mute / Unmute Microphone"]
    UC8["UC-08: Reset All Training Drills"]
    UC9["UC-09: Manually Trigger Hazard / Evaluate"]

    Trainee --> UC1
    Trainee --> UC2
    Trainee --> UC3
    Trainee --> UC4
    Trainee --> UC5
    Trainee --> UC6
    Trainee --> UC7
    Trainee --> UC8

    UC2 -.->|"UDP speak"| VoiceBridge
    UC4 -.->|"UDP speak"| VoiceBridge
    UC5 -.->|"UDP speak"| VoiceBridge
    UC6 <-->|"Mic + UDP captions"| VoiceBridge
    UC7 -->|"UDP toggle_mute"| VoiceBridge

    Instructor --> UC8
    Instructor --> UC9
```

---

## 2. Detailed Use Cases

### UC-01: Navigate Workshop & Handle Welding Torch
- **Actor:** Trainee
- **Source:** `WorkerController.cs`, `TorchPickup.cs`
- **Preconditions:** Play mode active; `WorkerController.InputEnabled == true`.
- **Main Flow:**
  1. Trainee walks (`WASD`) or runs (`Left Shift` + `WASD`) and looks around (`Mouse`).
  2. Trainee approaches `Torch` within `2.0 m` (`SampleScene` `pickupRange`) while fire alarm is inactive.
  3. `FireAlarmPromptUI` shows `"Press F to pick up torch"`.
  4. Trainee presses `F`; torch attaches to `mixamorig:RightHand` with colliders disabled.
  5. Trainee presses `F` again; `PlaceInFrontOfPlayerOnTable()` raycasts onto `WeldBench_Top` or `WeldingMachine` (falling back to bounds check or floor drop).
- **Postcondition:** Torch is held or safely placed.

### UC-02: Complete Scenario 1 — Fire Outbreak (PASS Extinguisher)
- **Actor:** Trainee
- **Source:** `ScenarioProgressionManager.cs`, `FireEmergencySystem.cs`, `FireExtinguisherInteraction.cs`
- **Preconditions:** `ScenarioProgressionManager` waits `2.0 s` after scene load and calls `StartScenario1_FireOutbreak()`.
- **Main Flow:**
  1. Flames, smoke, flickering `FireLight`, flashing `EmergencyRedLight`, pressed `EmergencyButton` cap, and `emergency_alarm.wav` activate; Voice AI speaks PASS instructions.
  2. Trainee approaches `FireExtinguisher` on `Wall_West` (within `2.5 m`) and presses `E`.
  3. Extinguisher attaches to `HeadPivot` (auto-dropping `Torch` if held); Voice AI gives aiming guidance.
  4. Trainee approaches fire (`<= 12 m` effective max, `<= 65°` cone) and holds `Left Click` (or `Space`) to spray particles + hiss audio.
  5. `_extinguishProgress` climbs over `2.2 s` (`SampleScene` override), shrinking `FireEffect`, `SmokeEffect`, and `FireLight`.
  6. At `_extinguishProgress >= 0.88f`, `CompleteExtinguish()` resets fire, silences beacon/alarm, marks Scenario 1 `Completed` (`✔`), and starts `4.0 s` countdown to Scenario 2.
- **Alternate Flow:** Releasing spray before `0.88f` triggers `UpdateFireRecovery()`, reducing progress by `0.35/s` so the fire regains intensity.

### UC-03: Silence Emergency Alarm via Wall Button
- **Actor:** Trainee (or Editor developer clicking button)
- **Source:** `EmergencyButtonPress.cs`
- **Preconditions:** `FireEmergencySystem.IsActive == true`.
- **Main Flow:**
  1. Trainee moves within `3.0 m` (`pressRange`) of `EmergencyButton`.
  2. `FireAlarmPromptUI` displays `"Press F to stop fire alarm"`.
  3. Trainee presses `F`; `EmergencyButtonPress.Press()` calls `FireEmergencySystem.ResetEmergency()`.
- **Note:** Pressing the emergency button silences the fire emergency visuals/alarm, **without** calling `ScenarioProgressionManager.OnFireOutbreakCompleted()`. Scenario 1 only marks `Completed` when extinguished via `FireExtinguisherInteraction.CompleteExtinguish()`.

### UC-04: Complete Scenario 2 — Gas Leakage
- **Actor:** Trainee
- **Source:** `ScenarioProgressionManager.cs`, `GasLeakScenario.cs`
- **Preconditions:** `4.0 s` after Scenario 1 completes (or manual `G` key press).
- **Main Flow:**
  1. `GasLeakScenario.TriggerGasLeak()` activates `DetachedHoseNozzle` on the floor `0.55 m` ahead of the worker, re-routes `GasBottle_Acetylene_Hose` (`HoseRig.end`), starts white gas jet particles + 3D hiss audio, and triggers Voice AI warning.
  2. Trainee runs to `GasBottleRack` (within `2.4 m`) and sees `"Press E to shut off cylinder valves & isolate gas leak"`.
  3. Trainee presses `E`; `ShutOffGasValves()` rotates `GasBottle_Acetylene/Handwheel` to `(0, 90, 0)`, stops gas jet & hiss, triggers Voice AI confirmation, and calls `ScenarioProgressionManager.OnGasLeakCompleted()`.
- **Postcondition:** Scenario 2 marked `Completed` (`✔`); `4.0 s` timer begins for Scenario 3.

### UC-05: Complete Scenario 3 — Electrical Hazard (MCB Panel)
- **Actor:** Trainee
- **Source:** `ScenarioProgressionManager.cs`, `ElectricMCBBox.cs`
- **Preconditions:** `4.0 s` after Scenario 2 completes.
- **Main Flow:**
  1. `ElectricMCBBox.ActivateHazard()` starts 50Hz mains hum, pulsing red `LED_Fault`, and random spark bursts (`2.2 s–5.8 s`).
  2. If trainee enters `1.1 m` (`hazardRange`) during a spark, HUD warns `"DANGER: High Voltage Electrical Arc! Keep clear."` for `2.5 s`.
  3. Trainee approaches within `2.2 m` looking within `75°` of `ElectricMCBBox` and presses `E`.
  4. `ToggleIsolation()` stops all coroutines/sparks/smoke/hum, drops `ToggleHandle` and `MCB_Switch_5/Toggle`, plays breaker trip clack, turns `LED_Fault` steady green, speaks confirmation, and calls `ScenarioProgressionManager.OnElectricalHazardCompleted()`.
- **Postcondition:** All 3 drills marked `Completed`; HUD displays `"★ ALL 3 SAFETY DRILLS COMPLETED! ★"`.

### UC-06: Ask Voice AI a Safety Question
- **Actor:** Trainee
- **Source:** `voice_unity_bridge.py`, `VoiceHUDController.cs`
- **Preconditions:** `voice_unity_bridge.py` running; mic unmuted (`_isMuted == false`).
- **Main Flow:**
  1. Trainee speaks a safety query (e.g., *"Where is the exit?"* or *"There are electric sparks"*).
  2. Python captures `2.5 s` audio chunk, passes RMS gate (`>= 0.015`), transcribes via Whisper VAD, filters hallucinations, and sends `player_caption` to Unity (`5006`).
  3. Unity displays `You: "..."` in Cyan for `5.0 s`.
  4. Python matches keywords in `EMERGENCY_RULES`, sends `status: processing`, spawns Piper TTS (`en_US-lessac-medium`), sends `system_caption`, sends `status: speaking`, plays audio, drains mic queue, and returns to `status: listening`.
- **Alternate Flow:** If no keyword in `EMERGENCY_RULES` matches, Python logs `"No safety action required. Staying silent."` and emits no TTS reply.

### UC-07: Mute / Unmute Voice Microphone
- **Actor:** Trainee
- **Source:** `VoiceHUDController.cs`, `voice_unity_bridge.py`
- **Main Flow:** Trainee presses `V` in Unity → `VoiceHUDController.ToggleMute()` updates top-right status (`MIC MUTED` red / `MIC ACTIVE` green) and sends `{"type": "toggle_mute"}` to Python port `5005` → Python toggles `is_muted` and echoes authoritative `status` packet back to Unity.

### UC-08: Reset All Training Drills
- **Actor:** Trainee or Instructor
- **Source:** `ScenarioProgressionManager.cs`
- **Main Flow:** Pressing `R` stops transition coroutines, calls `ResetEmergency()`, `PutDown()` (if extinguisher held), `GasLeakScenario.ResetScenario()`, `ElectricMCBBox.ResetDormant()`, resets all three `DrillState` values to `Pending`, and restarts Scenario 1 after `2.0 s`.

### UC-09: Manual Hazard Triggers & Editor Tools
- **Actor:** Instructor / Developer
- **Source:** `WeldingTrainingAutoBuild.cs`, `ScenarioProgressionSetup.cs`, `GasLeakScenario.cs`
- **Flows:** Press `G` in Play mode to trigger/reset gas leak independently; or use `Tools > Welding Training > Trigger Fire Emergency` / `Trigger Gas Leak` / `Reset All Drills (Start Scenario 1)`.

---

## 3. Related Documents

- [User Journeys and Interaction Flow](./user-journeys-and-interaction-flow.md)
- [End-to-End Workflow](../04-WORKING-AND-WORKFLOWS/end-to-end-workflow.md)
- [Feature-Wise Working](../04-WORKING-AND-WORKFLOWS/feature-wise-working.md)
