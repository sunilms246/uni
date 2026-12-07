# Python Voice Bridge Implementation

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Provide a detailed line-by-line technical guide to `voice-safety-trainer/voice_unity_bridge.py` and `run_voice_bridge.bat`.

---

## 1. Execution & Launcher (`run_voice_bridge.bat`)

`voice-safety-trainer/run_voice_bridge.bat` performs three steps:
1. Changes working directory to `voice-safety-trainer\` (`cd /d "%~dp0"`). *(Crucial because `voice_unity_bridge.py` uses relative paths `"voices"` and `"out.wav"`.)*
2. Activates `venv\Scripts\activate.bat`.
3. Executes `python voice_unity_bridge.py`.

---

## 2. Core Configuration Constants (`voice_unity_bridge.py` L14–32)

| Constant | Value | Meaning |
|---|---|---|
| `DEVICE` | `None` | Default system microphone via `sounddevice` |
| `SR` | `16000` | `16 kHz` sampling rate expected by Whisper |
| `CHUNK_SEC` | `2.5` | `40,000` samples accumulated per transcription pass |
| `VOICE` | `"en_US-lessac-medium"` | Piper ONNX voice model inside `voices/` |
| `PORT_IN` / `PORT_OUT` | `5005` / `5006` | UDP receive (from Unity) and send (to Unity) ports |
| `UNITY_IP` | `"127.0.0.1"` | Initial Unity host; updated dynamically by `addr[0]` on incoming packets |
| `NOISE_GATE_RMS` | `0.015` | Minimum RMS amplitude required before running Whisper |
| `NOISE_HALLUCINATIONS` | 20 strings | Lowercase stripped phrases (`"thank you"`, `"amara.org"`, `"laughter"`, etc.) discarded as Whisper artifacts |

---

## 3. Threading & Concurrency Model

1. **Audio PortAudio Callback (`mic_callback`):** Runs on `sounddevice`'s high-priority audio thread. Checks `if not is_muted:` and copies channel 0 (`indata[:, 0].copy()`) into thread-safe `queue.Queue` `q`.
2. **UDP Receiver Thread (`listen_unity_commands`, daemon):** Listens on `0.0.0.0:5005`. Handles `"ping"`, `"toggle_mute"`, and `"speak"` (spawning a new `speak_audio` daemon thread).
3. **TTS Worker Thread (`speak_audio`):**
   - Calls `clean_text(text)` to remove Markdown formatting (`*#_`>-`) and numbered prefixes (`1)` / `2.`).
   - Sets `is_speaking = True`, sends `system_caption` and `status: speaking` to Unity.
   - Invokes `subprocess.run([sys.executable, "-m", "piper", "-m", VOICE, "--data-dir", "voices", "-f", "out.wav"], input=text.encode("utf-8"))`.
   - Reads `out.wav` via `wave.open()`, plays `int16` frames via `sd.play(audio_data, sr); sd.wait()`.
   - Calls `drain_queue()` to discard any mic audio captured during playback (preventing acoustic feedback loops), sets `is_speaking = False`, and sends `status: listening`.
   - *(Note: No mutex locks simultaneous `speak_audio` threads if multiple `speak` commands arrive back-to-back within milliseconds — see [Known Issues and Technical Debt](../11-MAINTENANCE-AND-OPERATIONS/known-issues-and-technical-debt.md).)*
4. **Main Audio Loop (`main`):** Polls `q.get(timeout=0.2)`, concatenates `2.5 s` chunks, skips if `is_speaking or is_muted`, evaluates RMS gate → Whisper VAD → hallucination filter → `find_safety_guidance()`, emits `player_caption`, and if a rule matches, emits `status: processing` + spawns `speak_audio`.

---

## 4. Related Documents

- [Standalone Voice Trainer Variants](./standalone-voice-trainer-variants.md)
- [Speech Recognition and VAD Pipeline](../07-ALGORITHMS-AND-AI/speech-recognition-and-vad-pipeline.md)
- [TTS and LLM Coaching Pipeline](../07-ALGORITHMS-AND-AI/tts-and-llm-coaching-pipeline.md)
- [Safety Knowledge Base and Intent Matching](../07-ALGORITHMS-AND-AI/safety-knowledge-base-and-intent-matching.md)
