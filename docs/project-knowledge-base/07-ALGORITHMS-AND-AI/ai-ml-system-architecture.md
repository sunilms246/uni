# AI/ML System Architecture

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document the AI/ML models, inference pipelines, and separation between the active deterministic Unity bridge and the optional Ollama LLM variants.

---

## 1. AI/ML Components Present in `Mynew`

All AI/ML inference lives exclusively in the **`voice-safety-trainer/`** Python directory and executes **100% locally** (no cloud APIs):

| AI Capability | Model / Library | Runtime Mode | Used in Active Unity Bridge (`voice_unity_bridge.py`)? | Used in Standalone / Legacy Scripts? |
|---|---|---|---|---|
| **Speech-to-Text (STT)** | `faster-whisper` (`WhisperModel("tiny.en", device="cpu", compute_type="int8")`) | Local CPU (CTranslate2 `int8`) | **Yes** | **Yes** (`assistant.py`, `training.py`, `live.py`) |
| **Voice Activity Detection (VAD)** | Silero VAD (integrated inside `faster-whisper` `vad_filter=True`) | Local CPU | **Yes** | **Yes** (`assistant.py`, `training.py`, `live.py`) |
| **Neural Text-to-Speech (TTS)** | `piper-tts` (`en_US-lessac-medium.onnx`, `63.2 MB`) | Local ONNX via subprocess | **Yes** | **Yes** (`assistant.py`, `training.py`, `test_tts.py`) |
| **Intent Classification** | Rule-based keyword matching (`EMERGENCY_RULES` / `HAZARDS`) | Deterministic Python | **Yes** | **Yes** (`assistant.py`, `training.py`, `live.py`) |
| **Generative Safety Coaching (LLM)** | `ollama` (`llama3.2:1b`) | Local Ollama server | **No** | **Yes** (`assistant.py`, `training.py`, `live.py`) |

---

## 2. Active Bridge AI Pipeline (`voice_unity_bridge.py`)

```mermaid
flowchart LR
    Mic["Microphone\n(16 kHz float32)"] --> Gate["RMS Energy Gate\n(>= 0.015)"]
    Gate --> VAD["Silero VAD\n(threshold=0.55, min_speech=350ms)"]
    VAD --> Whisper["faster-whisper\ntiny.en (int8, CPU, beam=1)"]
    Whisper --> Hall["Hallucination Filter\n(len>=3 & 20-phrase blocklist)"]
    Hall -->|"UDP player_caption"| Unity["Unity VoiceHUDController"]
    Hall --> Rules["EMERGENCY_RULES\n(9 Keyword Categories)"]
    Rules -->|"Match found"| Piper["piper-tts\nen_US-lessac-medium.onnx"]
    Unity -->|"UDP speak"| Piper
    Piper -->|"out.wav -> sd.play"| Speaker["Headset / Speakers"]
    Piper -->|"UDP system_caption + status"| Unity
```

---

## 3. Why `voice_unity_bridge.py` Omits Ollama LLM

- `voice_unity_bridge.py` deliberately runs **without** `ollama` to guarantee deterministic, low-latency, hallucination-free safety responses synchronized with Unity's 3-drill state machine.
- `assistant.py`, `training.py`, and `live.py` remain in `voice-safety-trainer/` as standalone/earlier variants that connect `faster-whisper` + `ollama` (`llama3.2:1b`) for open-ended coaching tips.

---

## 4. Related Documents

- [Speech Recognition and VAD Pipeline](./speech-recognition-and-vad-pipeline.md)
- [TTS and LLM Coaching Pipeline](./tts-and-llm-coaching-pipeline.md)
- [Safety Knowledge Base and Intent Matching](./safety-knowledge-base-and-intent-matching.md)
- [Model Evaluation and Limitations](./model-evaluation-and-limitations.md)
