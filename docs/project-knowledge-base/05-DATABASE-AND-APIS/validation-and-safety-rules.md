# Validation and Safety Rules

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document all runtime spatial/numeric validations, state-machine guards, Inspector clamping (`OnValidate`), and voice-recognition filtering rules.

---

## 1. State Machine & Progression Guards

| Component | Rule / Guard | Source Reference |
|---|---|---|
| `ScenarioProgressionManager` | `OnFireOutbreakCompleted()`, `OnGasLeakCompleted()`, `OnElectricalHazardCompleted()` ignore calls unless their corresponding `DrillState` is `DrillState.InProgress`. | `ScenarioProgressionManager.cs` (L143, L188, L233) |
| `FireEmergencySystem` | `TriggerEmergency()` returns immediately if `IsActive == true`. | `FireEmergencySystem.cs` (L192) |
| `GasLeakScenario` | `TriggerGasLeak()` returns if `_isLeakActive`; `ShutOffGasValves()` returns if `!_isLeakActive`. | `GasLeakScenario.cs` (L397, L477) |
| `TorchPickup` | Yields `F` key and prompts whenever `_fireSystem != null && _fireSystem.IsActive` (`fireAlarmPriority`). | `TorchPickup.cs` (L104–138) |
| `FireExtinguisherInteraction` | `Pickup()` auto-drops held torch via `torchPickup.DropTorch()`; prevents double-pickup (`if (_isHolding) return;`). | `FireExtinguisherInteraction.cs` (L252–261) |

---

## 2. Spatial, Aim, and Physics Validation Rules

| Interaction | Validation Formula / Threshold | Source Reference |
|---|---|---|
| **Extinguisher Pickup** | `Vector3.Distance(_worker.position, transform.position) <= pickupRange` (`2.5 m`) | `FireExtinguisherInteraction.cs` (L224–225) |
| **Extinguisher Fire Aim** | `distToFire <= Mathf.Max(12f, maxExtinguishDistance)` AND `Vector3.Angle(aimDir, toFire) <= Mathf.Max(65f, maxExtinguishAngle)` | `FireExtinguisherInteraction.cs` (L379–383) |
| **Extinguisher Wall Snap Return** | Returns to wall bracket if `distToHome < 3.2f`, else drops `0.85 m` forward on floor. | `FireExtinguisherInteraction.cs` (L528–540) |
| **Emergency Button Press** | `Vector3.Distance(cam.transform.position, transform.position) <= pressRange` (`3.0 m`). *(Line-of-sight `ClearLineToButton` exists on L171 but is only called by unused `IsAimedAt`.)* | `EmergencyButtonPress.cs` (L100, L186–190) |
| **Gas Rack Valve Shutoff** | `Vector3.Distance(_worker.position, _gasRack.position) <= rackInteractRange` (`2.4 m`) | `GasLeakScenario.cs` (L363–364) |
| **MCB Breaker Isolation** | `dist <= interactionRange` (`2.2 m`) AND `Vector3.Angle(_playerCamera.forward, toBox) <= 75f` | `ElectricMCBBox.cs` (L172–181) |
| **Torch Table Placement** | Raycasts `<= 2.4 m`; requires `hit.normal.y >= 0.65f` and ancestor named `"WeldBench_Top"` or `"WeldingMachine"`; clamps X/Z within surface bounds using renderer extents. | `TorchPickup.cs` (L353–426) |
| **Fire Proximity Trigger (Unused)** | Horizontal XZ distance to `bench.ClosestPoint(worker.position) <= 2.5f` sustained for `5.0 s` without stepping out. | `FireProximityTrigger.cs` (L129–171) |

---

## 3. Inspector Parameter Clamping (`OnValidate`)

- `WorkerController.OnValidate()`: `walkSpeed >= 0`, `runSpeed >= walkSpeed`, `acceleration >= 0.1`, `mouseSensitivity >= 0`.
- `WorkerProceduralWalk.OnValidate()`: `strideCycleLength >= 0.1`, `maxStrideFrequency >= 0.1`, `blendSpeed >= 0.1`.
- `HoseRig.OnValidate()`: `radius >= 0.001`, `slack >= 0`, `controlPoints` in `[2, 16]`, `radialSegments` in `[3, 16]`, `samplesPerSegment` in `[1, 16]`, `followSharpness >= 0.01`, `rebuildThreshold >= 0`, `maxRebuildsPerSecond >= 0`.

---

## 4. Python Voice Bridge Input Validation (`voice_unity_bridge.py`)

- Rejects audio when `is_speaking` or `is_muted` is true.
- **Level 1 (Energy Gate):** Rejects chunk if `RMS < 0.015`.
- **Level 2 (Silero VAD):** `threshold=0.55`, `min_speech_duration_ms=350`, `min_silence_duration_ms=500`, `speech_pad_ms=200`.
- **Level 3 (Length & Hallucination):** Drops text if empty or `len(spoken) < 3`, or stripped lowercase matches `NOISE_HALLUCINATIONS` (20 entries).
- **Level 4 (Relevance Gate):** `find_safety_guidance()` returns `None` if no keyword in `EMERGENCY_RULES` matches — ensuring no unsolicited TTS speech.

---

## 5. Related Documents

- [Complete UDP and Script API Reference](./complete-udp-and-script-api-reference.md)
- [Safety Knowledge Base and Intent Matching](../07-ALGORITHMS-AND-AI/safety-knowledge-base-and-intent-matching.md)
