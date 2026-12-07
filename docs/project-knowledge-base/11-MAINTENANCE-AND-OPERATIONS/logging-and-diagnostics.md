# Logging and Diagnostics

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document all runtime logs, Editor build logs, and Python console diagnostics emitted by `Mynew`.

---

## 1. Unity Editor Build Log (`Temp/welding_build_log.txt`)

`WeldingTrainingBuildLog` (`Assets/Editor/WeldingTraining/WeldingTrainingAutoBuild.cs` L13–37) mirrors build messages both to Unity Console (`[WeldingTraining] ...`) and to `Temp/welding_build_log.txt` (with `HH:mm:ss.fff` timestamps) so external tools can verify auto-build completion without inspecting the Console window.

---

## 2. Unity Runtime Console Log Prefixes

| Prefix | Source Script | Logged Events |
|---|---|---|
| `[ScenarioProgressionManager]` | `ScenarioProgressionManager.cs` | Auto-instantiation, `'R'` reset, Scenario 1/2/3 ACTIVE and COMPLETED transitions. |
| `[VoiceHUD]` | `VoiceHUDController.cs` | UDP port `5006` bind success/warning, UDP receive errors, JSON parse warnings, Python send warnings. |
| `FireAlarmPromptUI.ShowPrompt` | `FireAlarmPromptUI.cs` | Prompt text shown + active flag; warning if `promptText` is null. |
| `[FireExtinguisher]` | `FireExtinguisherInteraction.cs` | Pickup, put down, complete extinguish. |
| `TorchPickup.PickupTorch` | `TorchPickup.cs` | Torch/rightHand resolution and parent assignment. |
| `[GasLeakScenario]` | `GasLeakScenario.cs` | Auto-instantiation, hose detachment, valve shutoff, scenario reset. |
| `[ElectricMCBBox]` | `ElectricMCBBox.cs` | Scenario 3 hazard activation, breaker trip isolation, breaker reset. |
| `[WorkerController]` | `WorkerController.cs` | Single warning if `Animator` lacks float parameter `"Speed"`. |
| `[FollowCam]` / `[Walk]` | `WorkerFollowCamera.cs` / `WorkerProceduralWalk.cs` | Missing target or missing `Hips` bone warnings. |

---

## 3. Python Bridge Console Output (`voice_unity_bridge.py`)

- Startup banner: listening port (`5005`), sending port (`5006`), Whisper model readiness, noise filter active message.
- `[Player Spoke]: "<text>" (RMS: <float>)` — Transcribed player utterance passing all 3 filter stages.
- `[Bridge] No safety action required. Staying silent.` — Valid speech that matched no `EMERGENCY_RULES` keyword.
- `[Safety AI Speaking]: "<text>"` — Text sent to Piper TTS.
- `[Bridge] Microphone Mute toggled: <bool>` — Sent on `toggle_mute` command from Unity.
- `[TTS Error]` / `[Bridge] Error sending to Unity` — Runtime exceptions.

---

## 4. Related Documents

- [Error and Exception Flow](../04-WORKING-AND-WORKFLOWS/error-and-exception-flow.md)
- [Troubleshooting](./troubleshooting.md)
