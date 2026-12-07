# Standalone Voice Trainer Variants

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document the other four Python scripts in `voice-safety-trainer/` (`assistant.py`, `training.py`, `live.py`, `test_tts.py`), their differences from `voice_unity_bridge.py`, and their current operational roles.

---

## 1. Script Comparison Matrix

| Script | Purpose | STT | LLM (`ollama`) | TTS (`piper`) | Unity UDP | Status |
|---|---|---|---|---|---|---|
| `voice_unity_bridge.py` | Active Unity HUD voice bridge | `faster-whisper` (`tiny.en`, `int8`, VAD + RMS gate) | None (`EMERGENCY_RULES`) | Yes (`en_US-lessac-medium`) | Yes (`5005`/`5006` active schema) | **Active Production Bridge** |
| `assistant.py` | Standalone construction safety voice assistant | `faster-whisper` (`tiny.en`, `int8`, `CHUNK_SEC=3`, `beam_size=3`) | Yes (`llama3.2:1b`, streaming sentences) | Yes | No | **Standalone CLI Tool** |
| `training.py` | Legacy UDP scenario evaluation & coaching | `faster-whisper` (`tiny.en`, `int8`, `CHUNK_SEC=3`) | Yes (`llama3.2:1b`, coaching missed steps) | Yes | Yes (`5005`/`5006` **legacy schema**) | **Legacy Prototype** |
| `live.py` | Minimal live STT + LLM console demo | `faster-whisper` (`tiny.en`, `int8`, `CHUNK_SEC=3`) | Yes (`llama3.2:1b`, console print) | No | No | **Early Prototype** |
| `test_tts.py` | Piper TTS smoke test | No | No | Yes | No | **Diagnostic Utility** |

---

## 2. Detailed Notes on Each Variant

### 2.1 `assistant.py` (175 lines)
- Defines 6 construction hazard categories (`FIRE`, `GAS LEAK`, `FALL OR INJURY`, `ELECTRICAL HAZARD`, `COLLAPSE`, `WELDING`).
- Uses `listen()` to accumulate `3 s` chunks up to `MAX_WAIT_SEC = 15` until speech pauses, seeded with `initial_prompt="Construction safety..."`.
- Supports `EXIT_PHRASES` (`"exit program"`, `"stop program"`, `"quit program"`, `"stop listening"`) and `OK_WORDS` (`"ok"`, `"okay"`, `"thank you"`, `"thanks"`, `"got it"`, `"understood"`).
- Speaks deterministic `HAZARDS[hazard]["steps"]`, then streams 2 extra non-obvious tips (`max 40 words`, `temperature=0.2`, `num_predict=90`) sentence-by-sentence through Piper TTS via `speak_llm()`.

### 2.2 `training.py` (162 lines)
- Listens on UDP `5005` for `{"type": "scenario", "name": "fire" | "welding"}`.
- Evaluates worker spoken transcript against checklists (`6` actions for `"fire"`, `7` actions for `"welding"`), computes percentage `score = round(100 * len(done) / total)`, sends `feedback` JSON, and if `missed` is non-empty, uses Ollama `coach()` (`num_predict=80`) to give 2 plain sentences of feedback.
- **Compatibility Warning:** Its UDP packet types (`scenario`, `scenario_started`, `transcript`, `feedback`, `coach`) are **not** compatible with `VoiceHUDController.cs`.

### 2.3 `live.py` (98 lines)
- Early console-only script detecting 6 hazards (`FIRE`, `GAS LEAK`, `FALL / INJURY`, `ELECTRICAL`, `COLLAPSE`, `FLOOD / EXPLOSION`) and printing 3 numbered instructions from Ollama (`num_predict=120`).

### 2.4 `test_tts.py` (17 lines)
- Synthesizes and plays `"Fire detected. Move to the nearest fire exit. Do not use the lift."` using `en_US-lessac-medium` from `voices/`.

---

## 3. Related Documents

- [Python Voice Bridge Implementation](./python-voice-bridge-implementation.md)
- [TTS and LLM Coaching Pipeline](../07-ALGORITHMS-AND-AI/tts-and-llm-coaching-pipeline.md)
- [UDP Protocol and Message Lifecycle](../04-WORKING-AND-WORKFLOWS/udp-protocol-and-message-lifecycle.md)
