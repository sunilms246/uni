# Speech Recognition and VAD Pipeline

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Detail the microphone capture, chunking, acoustic noise gating, Silero VAD filtering, `faster-whisper` transcription, and anti-hallucination stages.

---

## 1. Audio Capture & Chunking (`voice_unity_bridge.py`)

- **Stream Config:** `sd.InputStream(device=None, samplerate=16000, channels=1, dtype="float32", callback=mic_callback)` (L198).
- **Mute Handling:** `mic_callback` only pushes frames to `queue.Queue` `q` when `not is_muted` (L95–97).
- **Windowing:** Main loop accumulates frames until `n >= 40000` samples (`SR * CHUNK_SEC = 16000 * 2.5`), concatenates them into a 1D `numpy` array `audio`, and resets `buf`.
- **Echo Prevention:**
  - While `is_speaking` is `True`, incoming chunks are skipped (L217).
  - Immediately after TTS playback finishes, `speak_audio()` calls `drain_queue()` (L143) to flush any speaker bleed captured while the AI was talking.

---

## 2. Three-Stage Filtering & Transcription

### Stage 1: RMS Energy Noise Gate
```python
rms = float(np.sqrt(np.mean(np.square(audio))))
if rms < 0.015:  # NOISE_GATE_RMS
    continue
```
Rejects silence, fan hum, and faint background clicks before invoking Whisper.

### Stage 2: Whisper Transcription with Silero VAD
```python
segments, _ = model.transcribe(
    audio,
    language="en",
    beam_size=1,
    vad_filter=True,
    vad_parameters=dict(
        threshold=0.55,
        min_speech_duration_ms=350,
        min_silence_duration_ms=500,
        speech_pad_ms=200
    ),
    condition_on_previous_text=False
)
```
- `condition_on_previous_text=False` prevents repetitive hallucination loops across chunks.
- `min_speech_duration_ms=350` discards sharp transient noises (keyboard/mouse clicks).

### Stage 3: Length & Hallucination Blocklist
- Drops strings shorter than `3` characters (`len(spoken) < 3`).
- Strips punctuation (`re.sub(r"[^a-zA-Z0-9\s]", "", spoken.lower()).strip()`) and drops exact matches against the 20-item `NOISE_HALLUCINATIONS` set (`"thank you"`, `"thanks for watching"`, `"amara.org"`, `"subtitles"`, `"laughter"`, `"applause"`, `"music"`, etc.).

---

## 3. Comparison with Standalone Scripts (`assistant.py` / `training.py` / `live.py`)

| Parameter | `voice_unity_bridge.py` | `assistant.py` | `training.py` | `live.py` |
|---|---|---|---|---|
| `CHUNK_SEC` | `2.5` | `3` | `3` | `3` |
| `NOISE_GATE_RMS` | `0.015` | None | None | None |
| `beam_size` | `1` | `3` | `1` | `1` |
| `vad_parameters` | Custom (`0.55`, `350 ms`, `500 ms`, `200 ms`) | `min_silence_duration_ms=500` | Default | Default |
| `initial_prompt` | None | `"Construction safety. Fire in the building..."` | None | None |
| `NOISE_HALLUCINATIONS` | 20 phrases | None | None | None |

---

## 4. Related Documents

- [AI/ML System Architecture](./ai-ml-system-architecture.md)
- [Safety Knowledge Base and Intent Matching](./safety-knowledge-base-and-intent-matching.md)
- [Model Evaluation and Limitations](./model-evaluation-and-limitations.md)
