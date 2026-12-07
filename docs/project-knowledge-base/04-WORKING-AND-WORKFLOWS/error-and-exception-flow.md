# Error and Exception Flow

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document how errors, missing references, network failures, TTS errors, and edge cases are handled across C# runtime scripts, Editor builders, and Python scripts.

---

## 1. Unity Runtime Error & Defensive Handling

| Component | Failure / Edge Condition | Handling Mechanism | Source Reference |
|---|---|---|---|
| **`VoiceHUDController`** | Port `5006` already bound or socket closed | `StartNetworkListener()` catches `Exception` and logs `[VoiceHUD] Failed to bind UDP port ...`; `ReceiveThreadLoop()` breaks cleanly on `SocketException` and logs warnings on other exceptions. `OnDestroy()` wraps `Close()` and `Thread.Abort()` in `try/catch`. | `VoiceHUDController.cs` (L108–113, L137–176) |
| **`VoiceHUDController`** | Malformed UDP JSON packet | `HandleIncomingPacket()` wraps `JsonUtility.FromJson<VoicePacket>` in `try/catch`, logs warning, and ignores null/empty `packet.type`. | `VoiceHUDController.cs` (L207–237) |
| **`VoiceHUDController`** | Python bridge offline when calling `SendToPython()` | UDP `sender.Send()` does not fail if port `5005` has no listener (connectionless UDP); catches `Exception` and logs warning if network stack fails. | `VoiceHUDController.cs` (L178–192) |
| **`ScenarioProgressionManager`** | Component missing from scene or duplicate instance | `[RuntimeInitializeOnLoadMethod]` auto-instantiates if missing; `Awake()` destroys duplicate script (`Destroy(this)`). Note: if `VoiceHUDController` is missing, `BroadcastVoiceAndCaption` silently skips voice/caption without error. | `ScenarioProgressionManager.cs` (L50–70, L277–285) |
| **`ScenarioProgressionManager`** | Unescaped control chars in `speak` JSON | Escapes `"` (`message.Replace("\"", "\\\"")`), though newlines/backslashes are not escaped in manual string concatenation. | `ScenarioProgressionManager.cs` (L283) |
| **`FireEmergencySystem`** | Missing `emergencyAlarm` AudioClip or light intensity read as `0` | Checks `emergencyAlarm != null` before `.Play()`; falls back to `defaultFireLightIntensity` (`3.2f`) and `defaultRedLightIntensity` (`4.5f`) so lights never get stuck at `0`. | `FireEmergencySystem.cs` (L99–117, L217–221) |
| **`FireExtinguisherInteraction`** | Missing `Smoke_Particles` material in `Resources` or missing `HeadPivot` | Falls back to copying `sharedMaterial` from scene's `SmokeEffect`; falls back from `HeadPivot` → `_playerCamera` → `_worker`. | `FireExtinguisherInteraction.cs` (L263, L685–700) |
| **`WorkerController`** | `Animator` missing `"Speed"` float parameter | `CacheAnimator()` checks parameter table once and logs a single warning (`_speedHashValid = false`) instead of spamming errors every `Update()`. | `WorkerController.cs` (L71–93) |
| **`WorkerFollowCamera`** | Missing `target` at `Start()` | Logs warning and sets `enabled = false`. | `WorkerFollowCamera.cs` (L47–52) |
| **`WorkerProceduralWalk`** | Missing `Hips` bone on rig | Logs warning and sets `Enabled = false`. | `WorkerProceduralWalk.cs` (L101–105) |

---

## 2. Unity Editor Builder Error Handling (`WeldingTrainingAutoBuild`)

- `TryAutoRun()` sets `SessionState.SetBool(SessionKey, true)` **before** executing builders so an exception never causes an infinite domain-reload retry loop (`WeldingTrainingAutoBuild.cs` L80–81).
- `Run()` skips execution if `EditorApplication.isPlayingOrWillChangePlaymode` is true or if the active scene is not `"SampleScene"`.
- Exceptions during build are caught, written to `Temp/welding_build_log.txt` (`BUILD FAILED: ...`), and logged via `Debug.LogError`.

---

## 3. Python Voice Bridge Error Handling (`voice_unity_bridge.py`)

| Failure Condition | Handling Mechanism | Source Reference |
|---|---|---|
| `SO_REUSEADDR` unsupported | Wrapped in `try/except Exception: pass`. | `voice_unity_bridge.py` (L77–80) |
| `send_to_unity()` socket error | Caught and printed as `[Bridge] Error sending to Unity: {e}`. | `voice_unity_bridge.py` (L83–88) |
| `piper` CLI failure or missing voice ONNX | `speak_audio()` catches `Exception`, prints `[TTS Error] {e}`, still drains `q`, resets `is_speaking = False`, and sends `{"type": "status", "state": "listening"}` so bridge does not deadlock in `speaking` state! | `voice_unity_bridge.py` (L130–145) |
| Malformed JSON in `listen_unity_commands()` | Catches `Exception`, sleeps `0.1 s`, continues listening loop. | `voice_unity_bridge.py` (L156–176) |
| Empty audio queue poll | Catches `queue.Empty` on `0.2 s` timeout and loops cleanly. | `voice_unity_bridge.py` (L204–207) |
| `Ctrl+C` shutdown | Caught in `__main__` block as `KeyboardInterrupt`, prints clean exit message. | `voice_unity_bridge.py` (L267–271) |

---

## 4. Related Documents

- [Logging and Diagnostics](../11-MAINTENANCE-AND-OPERATIONS/logging-and-diagnostics.md)
- [Troubleshooting](../11-MAINTENANCE-AND-OPERATIONS/troubleshooting.md)
- [Known Issues and Technical Debt](../11-MAINTENANCE-AND-OPERATIONS/known-issues-and-technical-debt.md)
