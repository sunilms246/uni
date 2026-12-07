# Voice Bridge and Audio Testing

**Implementation Status:** `VERIFIED` (existing scripts inspected; not executed during documentation audit)  
**Document Purpose:** Document existing diagnostic scripts and verification workflows for `voice-safety-trainer/` and procedural audio.

---

## 1. Existing Diagnostic Scripts

### 1.1 `voice-safety-trainer/test_tts.py`
- **Purpose:** Isolated smoke test verifying that `piper-tts`, `voices/en_US-lessac-medium.onnx`, `wave`, `numpy`, and `sounddevice` playback work together without Whisper or Unity.
- **Behavior:** Synthesizes `"Fire detected. Move to the nearest fire exit. Do not use the lift."` into `out.wav` and plays it on default audio output.
- **Execution Command (inside `voice-safety-trainer/` with `venv` active):** `python test_tts.py`

### 1.2 `voice-safety-trainer/live.py`
- **Purpose:** Standalone microphone STT + Ollama LLM test without Unity UDP or Piper TTS.
- **Behavior:** Streams `3 s` chunks, transcribes via `faster-whisper`, detects 6 hazard keywords, prints `Immediate steps` and `AI advice` to console.

### 1.3 `voice-safety-trainer/voice_unity_bridge.py` Console Telemetry
- Logs `[Player Spoke]: "<text>" (RMS: <value>)` on every valid speech chunk.
- Logs `[Bridge] No safety action required. Staying silent.` when no rule matches.
- Logs `[Safety AI Speaking]: "<text>"` whenever Piper TTS plays.
- Logs `[Bridge] Microphone Mute toggled: <bool>` on UDP `toggle_mute`.

---

## 2. Manual UDP Integration Test Checklist

1. Launch `voice-safety-trainer\run_voice_bridge.bat` and wait for `"Whisper model ready! Listening to microphone..."` and the spoken `"Emergency Voice System online..."` greeting.
2. Enter Play mode in `SampleScene.unity`.
3. Verify `VoiceStatusText` (top-right) displays green `MIC ACTIVE [V to Mute]`.
4. Press `V` → confirm `MIC MUTED [V to Talk]` in Unity and `[Bridge] Microphone Mute toggled: True` in Python console. Press `V` again to unmute.
5. Speak `"There is a fire"` → confirm Cyan `You: "There is a fire"` followed by Gold `Safety AI: ...` and spoken TTS.
6. Confirm Scenario 1 startup triggers `Safety AI` speech (`speak` UDP packet from Unity → Python).

*(Note: No automated test suite was run during this documentation task; steps above are derived directly from `VoiceHUDController.cs` and `voice_unity_bridge.py`.)*

---

## 3. Related Documents

- [Testing Strategy](./testing-strategy.md)
- [Python Voice Bridge Implementation](../06-IMPLEMENTATION/python-voice-bridge-implementation.md)
- [Troubleshooting](../11-MAINTENANCE-AND-OPERATIONS/troubleshooting.md)
