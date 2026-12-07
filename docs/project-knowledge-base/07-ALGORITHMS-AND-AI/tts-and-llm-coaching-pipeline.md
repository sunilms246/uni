# TTS and LLM Coaching Pipeline

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document how neural Text-to-Speech (`piper-tts`) operates across the project and how `ollama` (`llama3.2:1b`) operates in the standalone coaching variants.

---

## 1. Piper Neural Text-to-Speech Pipeline

Used by `voice_unity_bridge.py`, `assistant.py`, `training.py`, and `test_tts.py`.

### 1.1 Voice Model Assets (`voice-safety-trainer/voices/`, gitignored)
- `en_US-lessac-medium.onnx` (`63,201,294` bytes)
- `en_US-lessac-medium.onnx.json` (`4,885` bytes)

### 1.2 Synthesis & Playback Flow (`voice_unity_bridge.py` L109–145)
1. **Text Cleaning (`clean_text`):**
   - Replaces Markdown characters `[*#_`>\-]+` with spaces.
   - Removes numbered list markers `\b\d+[.)]\s*`.
   - Collapses whitespace.
2. **Subprocess Invocation:**
   ```python
   subprocess.run(
       [sys.executable, "-m", "piper", "-m", "en_US-lessac-medium", "--data-dir", "voices", "-f", "out.wav"],
       input=text.encode("utf-8"), check=True, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL
   )
   ```
3. **Playback:** Opens `out.wav` via stdlib `wave`, reads `int16` frames into `numpy`, plays via `sd.play(audio_data, sr)`, blocks on `sd.wait()`, and calls `drain_queue()`.

---

## 2. Ollama LLM Coaching Pipeline (Standalone / Legacy Variants Only)

Three scripts in `voice-safety-trainer/` invoke `ollama.chat(model="llama3.2:1b", ...)` locally:

| Script | Function | Prompt & Constraints | Output Handling |
|---|---|---|---|
| `assistant.py` | `speak_llm(text, hazard)` | System prompt passes `{hazard}`; requests 2 short extra non-obvious tips, plain sentences, max `40` words (`num_predict: 90`, `temperature: 0.2`, `stream=True`). | Buffers streamed tokens, splits on sentence boundaries `(?<=[.!?])\s+`, speaks each sentence via Piper. |
| `training.py` | `coach(text, missed)` | Passes what worker said + `missed` checklist items; requests 2 short plain sentences (`num_predict: 80`, `temperature: 0.2`). | Sends `{"type": "coach", "text": tip}` over UDP `5006` and speaks `tip` via Piper. |
| `live.py` | `ask_llm(text, hazard)` | System prompt passes `{hazard}`; requests 3 short numbered safety instructions, max `50` words (`num_predict: 120`, `temperature: 0.2`). | Prints response to stdout (no TTS). |

---

## 3. Related Documents

- [AI/ML System Architecture](./ai-ml-system-architecture.md)
- [Standalone Voice Trainer Variants](../06-IMPLEMENTATION/standalone-voice-trainer-variants.md)
- [Model Evaluation and Limitations](./model-evaluation-and-limitations.md)
