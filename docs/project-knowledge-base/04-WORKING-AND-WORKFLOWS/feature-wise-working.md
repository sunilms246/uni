# Feature-Wise Working

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document each major feature's internal workflow: starting point, inputs, validation, processing, outputs, failure scenarios, and source files.

---

## 1. Feature 1: Fire Outbreak & Extinguisher Suppression
- **Starting Point:** `ScenarioProgressionManager.StartScenario1_FireOutbreak()` (auto after `2.0 s`), or `Tools > Welding Training > Trigger Fire Emergency`, or `TorchPickup.UpdateHeldTorchHazard()` (`10 s` hold if progression manager is absent).
- **Inputs:** Worker position, `E` key (`Pickup` / `PutDown`), `Left Click` or `Space` (`Spray`), Camera forward aim vector.
- **Validation & Processing:**
  - Pickup requires `Vector3.Distance(_worker.position, transform.position) <= 2.5f` (`pickupRange`).
  - Aim validation in `UpdateSpraying()`: `distToFire <= Mathf.Max(12f, maxExtinguishDistance)` and `angleToFire <= Mathf.Max(65f, maxExtinguishAngle)` against `FireAnchor` (or `FireEmergency`).
  - Progress rate: `Time.deltaTime / 2.2f` (`SampleScene.unity`); completes at `0.88f`. Release triggers recovery at `-0.35f * Time.deltaTime`.
- **Outputs:** Shrinking fire/smoke scales, dimming orange light, white spray particles, procedural hiss audio, green Scenario 1 completion tick, Voice AI confirmation.
- **Failure Scenarios:** Missing `HeadPivot` falls back to `_playerCamera.transform` or `_worker`; missing `FireAnchor` falls back to `FireEmergency`; pressing `EmergencyButton` (`F`) silences alarm/fire without marking Scenario 1 `Completed` (resetting the drill visually until restarted with `R` or re-triggered).
- **Files:** `FireEmergencySystem.cs`, `FireExtinguisherInteraction.cs`, `EmergencyButtonPress.cs`, `ScenarioProgressionManager.cs`.

---

## 2. Feature 2: Gas Leakage & Cylinder Valve Isolation
- **Starting Point:** `ScenarioProgressionManager.StartScenario2_GasLeakage()` (`4.0 s` after Scenario 1) or pressing `G` in Play mode.
- **Inputs:** `E` key near `GasBottleRack`, `G` key (test toggle).
- **Validation & Processing:**
  - `HandleRackInteraction()` checks `Vector3.Distance(_worker.position, _gasRack.position) <= 2.4f`.
  - On `E`, `ShutOffGasValves()` rotates `GasBottle_Acetylene/Handwheel` to `(0, 90, 0)` local Euler, stops `WhitePressurizedGasJet` & `PressurizedGasJetHiss`, and notifies `ScenarioProgressionManager.OnGasLeakCompleted()`.
  - Note: `ShutOffGasValves()` leaves `HoseRig.end` pointing at `DetachedHoseNozzle` (now stopped) until `ResetScenario()` (`R` or `G`) reattaches it to `Torch_Hose_Inlet`.
- **Outputs:** Detached floor brass nozzle + white vapor jet + 3D hiss audio → stopped valve + Voice AI confirmation + Scenario 2 completion tick.
- **Failure Scenarios:** If `GasBottleRack` is missing, falls back to `GasBottle_Acetylene`; if `Floor` is missing, uses `floorY = 0f`.
- **Files:** `GasLeakScenario.cs`, `HoseRig.cs`, `GasCylinderBuilder.cs`.

---

## 3. Feature 3: Electrical MCB Hazard & Breaker Trip
- **Starting Point:** `ScenarioProgressionManager.StartScenario3_ElectricalHazard()` (`4.0 s` after Scenario 2).
- **Inputs:** Worker position, `Main Camera` forward vector, `E` key.
- **Validation & Processing:**
  - `HandleInteraction()` requires `dist <= 2.2f` (`interactionRange`) AND `Vector3.Angle(_playerCamera.forward, toBox) <= 75f`.
  - Pressing `E` calls `ToggleIsolation()`:
    - First press (`_isIsolated = true`): stops coroutines/sparks/smoke/light/hum, plays `BreakerTrip` clip, sets `LED_Fault` steady green, notifies `ScenarioProgressionManager.OnElectricalHazardCompleted()`.
    - Second press (`_isIsolated = false`): restores handles, restarts 50Hz hum, resets spark timer, and resumes sparks (`"MCB breaker reset"`).
- **Failure Scenarios:** `EnsureReferences()` searches `"Interior/Main_Isolator/ToggleHandle"` while `ElectricMCBBoxBuilder` creates `"Interior/Main_Isolator_3Phase/ToggleHandle"`, so `_mainIsoHandle` resolves to `null` at runtime (fault breaker `MCB_Switch_5/Toggle` still moves and audio/LEDs/completion all work).
- **Files:** `ElectricMCBBox.cs`, `ElectricMCBBoxBuilder.cs`.

---

## 4. Feature 4: Torch Handling & Placement
- **Starting Point:** `TorchPickup.Update()` in Play mode.
- **Inputs:** `F` key, Camera aim ray.
- **Validation & Processing:**
  - Blocked when `_fireSystem.IsActive == true` (`fireAlarmPriority`).
  - Pickup requires `distToTorch <= 2.0f` (`SampleScene` override).
  - Drop (`PlaceInFrontOfPlayerOnTable()`): `Physics.RaycastAll` up to `2.4 m`, requires `hit.normal.y >= 0.65f` and parent named `"WeldBench_Top"` or `"WeldingMachine"`. Clamps X/Z inside surface bounds using renderer extents; falls back to floor placement (`0.85 m` forward) if no surface matches.
- **Files:** `TorchPickup.cs`.

---

## 5. Feature 5: Voice AI Bridge & Subtitles
- **Starting Point:** `VoiceHUDController.Start()` + `voice_unity_bridge.py` `main()`.
- **Inputs:** `V` key (mute toggle), UDP JSON packets (`5005`/`5006`), `16 kHz` microphone audio.
- **Processing & Outputs:** See [UDP Protocol and Message Lifecycle](./udp-protocol-and-message-lifecycle.md) and [Speech Recognition and VAD Pipeline](../07-ALGORITHMS-AND-AI/speech-recognition-and-vad-pipeline.md).
- **Files:** `VoiceHUDController.cs`, `voice-safety-trainer/voice_unity_bridge.py`.

---

## 6. Related Documents

- [End-to-End Workflow](./end-to-end-workflow.md)
- [Use Cases](../02-REQUIREMENTS-AND-USERS/use-cases.md)
- [Known Issues and Technical Debt](../11-MAINTENANCE-AND-OPERATIONS/known-issues-and-technical-debt.md)
