# Troubleshooting

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Provide practical, evidence-backed troubleshooting steps for common Unity, audio, UDP, and Python Voice Bridge issues.

---

## 1. Voice Bridge & Audio Issues

| Symptom | Likely Cause | Resolution |
|---|---|---|
| **Python bridge says `[TTS Error]` or speaks nothing** | `voices/en_US-lessac-medium.onnx` missing, or `voice_unity_bridge.py` launched from outside `voice-safety-trainer/` (breaking relative `"voices"` path). | Launch via `voice-safety-trainer\run_voice_bridge.bat` (`cd /d "%~dp0"`), or run `python -m piper.download_voices en_US-lessac-medium --data-dir voices`. |
| **Unity HUD stays on `MIC ACTIVE` but never hears speech** | `voice_unity_bridge.py` not running, mic muted at OS level, or speech quieter than `NOISE_GATE_RMS = 0.015`. | Check Python terminal for `[Player Spoke]`; verify Windows default microphone; speak closer/louder. |
| **`[VoiceHUD] Failed to bind UDP port 5006`** | Another Unity instance or process is already bound to UDP `5006`. | Close duplicate Unity Editor/Player instances or background processes listening on `5006`. |
| **Python bridge fails at startup on `sock.bind(("0.0.0.0", 5005))`** | Previous `voice_unity_bridge.py` or `training.py` instance still running on port `5005`. | Close the other Python terminal window before launching `run_voice_bridge.bat`. |
| **Using `training.py` shows no captions in Unity** | `training.py` uses legacy packet types (`scenario_started`, `transcript`, `feedback`, `coach`), which `VoiceHUDController.cs` does not handle. | Run `voice_unity_bridge.py` via `run_voice_bridge.bat` instead. |

---

## 2. Unity Scene, Rig & Scenario Issues

| Symptom | Likely Cause | Resolution |
|---|---|---|
| **Worker animations don't play (`Animator 'Worker_XBot' has no float parameter 'Speed'`)** | `PlayerAnimator.controller` missing clips or not bound to `Worker_XBot`. | Run **`Tools > Welding Training > Build Player Animator`** or **`Re-run Build Now`** in Edit mode; inspect `Temp/welding_build_log.txt`. |
| **Cannot pick up `Torch` (`F`) while fire is burning** | Intentional `fireAlarmPriority` lock in `TorchPickup.cs` (L104) gives `F` priority to `EmergencyButtonPress`. | Extinguish fire (`E` + `Left Click`) or silence alarm (`F` within `3 m` of `EmergencyButton`) first. |
| **Silencing Emergency Button (`F`) didn't advance Scenario 1 to Scenario 2** | `EmergencyButtonPress.Press()` resets `FireEmergencySystem` without calling `ScenarioProgressionManager.OnFireOutbreakCompleted()`. | Use the `FireExtinguisher` (`E` + `Left Click`) to extinguish the fire, or press `R` to restart Scenario 1. |
| **Cursor stuck hidden/locked after stopping Play mode** | `WorkerController.OnDisable()` normally unlocks cursor; if Editor paused instead of stopped, cursor remains locked. | Press `Esc` in Unity Editor Game view to release cursor. |
| **Auto-build did not run after pulling changes** | `SessionState` key `"WeldingTraining.AutoBuild.Handled.v4"` already marked true for current Editor session. | Click **`Tools > Welding Training > Re-run Build Now`**. |

---

## 3. Related Documents

- [Known Issues and Technical Debt](./known-issues-and-technical-debt.md)
- [Logging and Diagnostics](./logging-and-diagnostics.md)
- [Installation Guide](../10-INSTALLATION-AND-DEPLOYMENT/installation-guide.md)
