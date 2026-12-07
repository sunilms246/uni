# Complete UDP and Script API Reference

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Exhaustive specification of all UDP JSON messages (active and legacy) and all public C# component APIs across `Assets/Scripts/`.

---

## 1. Active UDP JSON Endpoints (`voice_unity_bridge.py` ↔ `VoiceHUDController.cs`)

### 1.1 Inbound to Python (`0.0.0.0:5005`)

#### `ping`
- **Purpose:** Verify bridge availability and retrieve initial mic mute status.
- **Request JSON:** `{"type": "ping"}`
- **Authentication / Validation:** None; `msg.get("type", "")` checked.
- **Response (UDP `5006`):** `{"type": "status", "state": "listening"}` or `{"type": "status", "state": "muted"}`
- **Source:** `VoiceHUDController.cs` (L68), `voice_unity_bridge.py` (L165–166)

#### `toggle_mute`
- **Purpose:** Flip microphone capture mute flag (`is_muted`) in Python.
- **Request JSON:** `{"type": "toggle_mute"}`
- **Response (UDP `5006`):** `{"type": "status", "state": "muted"}` or `{"type": "status", "state": "listening"}`
- **Source:** `VoiceHUDController.cs` (L261–266), `voice_unity_bridge.py` (L167–170)

#### `speak`
- **Purpose:** Request Python Piper TTS to speak a safety instruction or completion message aloud.
- **Request JSON:** `{"type": "speak", "text": "<UTF-8 string>"}`
- **Validation:** Ignores empty `text`; `clean_text()` strips Markdown/list markers (`*#_`>-` and `\b\d+[.)]\s*`).
- **Response Sequence (UDP `5006`):**
  1. `{"type": "system_caption", "sender": "Safety AI", "text": "<cleaned>", "timestamp": <float>}`
  2. `{"type": "status", "state": "speaking"}`
  3. *(After Piper + `sd.play()` finishes)* `{"type": "status", "state": "listening"}`
- **Source:** `ScenarioProgressionManager.cs` (L283), `FireEmergencySystem.cs` (L229), `FireExtinguisherInteraction.cs` (L297, L508), `GasLeakScenario.cs` (L461, L511), `ElectricMCBBox.cs` (L264, L300), `voice_unity_bridge.py` (L171–174)

---

### 1.2 Inbound to Unity (`*:5006`)

Parsed via `UnityEngine.JsonUtility.FromJson<VoicePacket>(json)` where `VoicePacket` has fields `type`, `sender`, `text`, `state` (`VoiceHUDController.cs` L199–205).

#### `player_caption`
- **JSON:** `{"type": "player_caption", "sender": "You", "text": "<spoken>", "timestamp": <float>}`
- **Effect:** Calls `ShowPlayerSubtitle(packet.text)` if non-whitespace (`_playerTimer = 5.0f`).

#### `system_caption`
- **JSON:** `{"type": "system_caption", "sender": "Safety AI", "text": "<reply>", "timestamp": <float>}`
- **Effect:** Calls `ShowSystemSubtitle(packet.text)` if non-whitespace (`_systemTimer = 7.5f`).

#### `status`
- **JSON:** `{"type": "status", "state": "listening" | "processing" | "speaking" | "muted"}`
- **Effect:** Sets `_currentVoiceState = packet.state` and `_isMuted = (packet.state == "muted")`.

---

## 2. Legacy UDP Protocol (`voice-safety-trainer/training.py` — Inactive with Current Unity HUD)

| Direction | `type` | Fields | Notes |
|---|---|---|---|
| Unity → Python (`5005`) | `"scenario"` | `{"type": "scenario", "name": "fire" \| "welding"}` | Not sent by any current C# script. |
| Python → Unity (`5006`) | `"scenario_started"` | `{"type": "scenario_started", "text": "<intro>"}` | Ignored by `VoiceHUDController`. |
| Python → Unity (`5006`) | `"transcript"` | `{"type": "transcript", "text": "<text>"}` | Ignored by `VoiceHUDController`. |
| Python → Unity (`5006`) | `"feedback"` | `{"type": "feedback", "score": int, "done": [], "missed": []}` | Ignored by `VoiceHUDController`. |
| Python → Unity (`5006`) | `"coach"` | `{"type": "coach", "text": "<tip>"}` | Ignored by `VoiceHUDController`. |

---

## 3. Public C# Script APIs (`Assets/Scripts/`)

| Class | Public Properties / Methods | Purpose |
|---|---|---|
| `ScenarioProgressionManager` | `Instance`, `fireOutbreakState`, `gasLeakageState`, `electricalHazardState`, `StartScenario1_FireOutbreak()`, `OnFireOutbreakCompleted()`, `StartScenario2_GasLeakage()`, `OnGasLeakCompleted()`, `StartScenario3_ElectricalHazard()`, `OnElectricalHazardCompleted()`, `ResetAllScenarios()`, `UpdateObjectiveUI(string pulseAlpha = "FF")` | Controls 3-drill progression and top-left HUD. |
| `VoiceHUDController` | `Instance`, `SendToPython(string json)`, `ShowPlayerSubtitle(string text)`, `ShowSystemSubtitle(string text)`, `ToggleMute()` | UDP IPC and movie-caption HUD. |
| `FireAlarmPromptUI` | `Instance`, `ShowPrompt(string message = null)`, `HidePrompt()` | Displays/hides bottom-center interaction prompt. |
| `FireEmergencySystem` | `Instance`, `IsActive`, `TriggerEmergency()`, `ResetEmergency()`, `ToggleEmergency()`, `CaptureLightBaselines()`, `CaptureButtonRest()`, `CaptureRedBase()` | Drives fire/smoke/lights/alarm/button state. |
| `EmergencyButtonPress` | `OnPressed`, `CanBePressed`, `Press()` | Toggles off active `FireEmergencySystem` and invokes `onPressed`. |
| `FireExtinguisherInteraction` | `IsHolding`, `IsSpraying`, `ExtinguishProgress`, `Pickup()`, `PutDown()` | Extinguisher pickup, spray, suppression, and return. |
| `FireProximityTrigger` | `DwellProgress`, `HasFired`, `System`, `OnIgnition`, `Resolve()`, `Rearm()`, `WithinRange()` | Proximity dwell fire trigger (unattached in scene). |
| `GasLeakScenario` | `Instance`, `IsLeakActive`, `IsValvesShutOff`, `TriggerGasLeak()`, `ShutOffGasValves()`, `ResetScenario()` | Acetylene hose detachment and valve shutoff. |
| `ElectricMCBBox` | `Instance`, `IsIsolated`, `IsHazardActive`, `ActivateHazard()`, `ResetDormant()`, `ToggleIsolation()`, `TriggerRandomSpark()` | 415V MCB fault arc simulation and breaker trip. |
| `TorchPickup` | `IsHolding`, `PickupTorch()`, `DropTorch()` | Welding torch attachment and surface drop. |
| `WorkerController` | `InputEnabled`, `HorizontalVelocity`, `IsGrounded`, `BodyYaw`, `HeadPitch`, `WalkSpeed`, `RunSpeed`, `Teleport(Vector3 position)` | First-person character movement and look. |
| `WorkerFollowCamera` | `OrbitWithLookYaw`, `YawOffset`, `PitchOffset`, `SnapToTarget()` | Third-person follow camera (disabled in scene). |
| `WorkerProceduralWalk` | `Enabled` | Procedural walk fallback. |
| `HoseRig` | `start`, `end`, `slack`, `radius`, `controlPoints`, `radialSegments`, `samplesPerSegment`, `followSharpness`, `rebuildThreshold`, `maxRebuildsPerSecond`, `material`, `Setup()`, `Rebuild()` | Dynamic Catmull-Rom hose mesh builder. |
| `TubeMeshFactory` | `Resample(IList<Vector3>, int)`, `Build(Vector3[], float, int, string)`, `WriteTo(Mesh, Vector3[], float, int)` | Static swept-tube mesh generator. |

---

## 4. Related Documents

- [UDP API Overview](./udp-api-overview.md)
- [UDP Protocol and Message Lifecycle](../04-WORKING-AND-WORKFLOWS/udp-protocol-and-message-lifecycle.md)
- [Validation and Safety Rules](./validation-and-safety-rules.md)
