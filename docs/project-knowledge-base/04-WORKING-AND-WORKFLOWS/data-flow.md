# Data Flow

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Trace all data sources, formats, transformations, in-memory storage, IPC transmissions, and outputs across `Mynew`.

---

## 1. End-to-End Data Flow Diagram

```mermaid
flowchart LR
    subgraph InputSources["Data Sources"]
        HID["Keyboard / Mouse / Gamepad\n(Input System Events)"]
        MIC["Microphone PCM Audio\n(16 kHz Mono float32)"]
        UNITY_ASSETS["Serialized Unity Assets\n(SampleScene.unity, .mat, .fbx, .wav)"]
        ONNX["Piper ONNX Voice Model\n(en_US-lessac-medium.onnx)"]
    end

    subgraph Processing["In-Memory Processing & Transformation"]
        MOVE["WorkerController\nDelta -> Yaw/Pitch + Velocity -> Animator Speed"]
        HOSE["HoseRig + TubeMeshFactory\nEndpoints -> Smoothed Catmull-Rom -> Mesh Vertices"]
        PROG["ScenarioProgressionManager\nDrillState Enum -> RichText HUD Strings + JSON"]
        STT["voice_unity_bridge.py\nPCM -> RMS -> Whisper VAD -> Text -> Keyword Rule"]
        TTS["piper-tts\nUTF-8 Text -> int16 PCM WAV"]
    end

    subgraph Outputs["Runtime Outputs & Side Effects"]
        SCREEN["1920x1080 Scaled Screen UI\n(Top-Left Objectives, Bottom Prompts/Captions)"]
        AUDIO3D["3D Spatial Audio + Speakers\n(Alarm, Gas Hiss, Arc Sparks, Voice TTS)"]
        DISK["Temporary Overwrite Only\n(voice-safety-trainer/out.wav)"]
    end

    HID --> MOVE --> SCREEN
    UNITY_ASSETS --> HOSE --> SCREEN
    PROG --> SCREEN
    PROG -->|"UDP JSON :5005"| TTS
    MIC --> STT -->|"UDP JSON :5006"| SCREEN
    STT --> TTS --> DISK --> AUDIO3D
    PROG --> AUDIO3D
```

---

## 2. Data Transformations by Pipeline

### 2.1 Audio & Speech Data Flow
1. **Capture:** `sounddevice.InputStream` delivers callback buffers (`indata[:, 0].copy()` as `numpy.float32` at `16000 Hz`) into `queue.Queue`.
2. **Chunking:** Main thread accumulates buffers until `n >= 40000` (`SR * 2.5 s`) and concatenates into a 1D array.
3. **Energy Gating:** `sqrt(mean(audio^2))` checked against `NOISE_GATE_RMS = 0.015`.
4. **Transcription:** `faster-whisper` (`tiny.en`, `int8`, Silero VAD) transforms PCM audio into English `segments`, joined into a string `spoken`.
5. **Sanitization & Matching:** Punctuation stripped via `re.sub(r"[^a-zA-Z0-9\s]", "", spoken.lower())` for `NOISE_HALLUCINATIONS` lookup; substring matching checks `EMERGENCY_RULES`.
6. **Serialization:** Packaged as UTF-8 JSON (`json.dumps(...)`) and sent over UDP to `127.0.0.1:5006`.
7. **Unity Deserialization:** `VoiceHUDController` enqueues raw JSON on background thread, then parses `JsonUtility.FromJson<VoicePacket>(json)` on main thread into Unity `Text.text` RichText strings.
8. **TTS Synthesis:** `clean_text()` strips Markdown/list markers (`*#_`>-` and `1)`), pipes UTF-8 text via `stdin` to `python -m piper`, writes `out.wav`, reads `int16` frames via `wave`, and outputs via `sd.play()`.

### 2.2 Procedural Mesh Data Flow (`HoseRig` → `TubeMeshFactory`)
1. `HoseRig.LateUpdate()` reads world `start.position` and `end.position`, applies exponential smoothing (`_smoothStart`, `_smoothEnd`).
2. When rate cap (`30 Hz`) and drift threshold (`0.005 m`) pass, `Rebuild()` generates `controlPoints` (`6` for cylinder hoses) with sinusoidal sag (`p.y -= droop * Mathf.Sin(Mathf.PI * t)`), transformed to local space.
3. `TubeMeshFactory.Resample()` applies Catmull-Rom spline interpolation (`5` samples/segment → `26` rings).
4. `TubeMeshFactory.WriteTo()` computes parallel-transport Frenet-like frames (`Quaternion.FromToRotation` on tangents) and writes `vertices`, `normals`, `uv`, `triangles` into `_filter.sharedMesh`.

### 2.3 Data Retention & Deletion
- **Runtime Simulation State:** Ephemeral; discarded on exit or reset (`R`).
- **Voice Audio Buffers:** Discarded immediately after `2.5 s` chunk evaluation or via `drain_queue()` after TTS playback.
- **`out.wav`:** Overwritten in place on each TTS invocation; no cleanup on exit.

---

## 3. Source-Code References

- `voice-safety-trainer/voice_unity_bridge.py`
- `Assets/Scripts/VoiceHUDController.cs`
- `Assets/Scripts/HoseRig.cs`
- `Assets/Scripts/TubeMeshFactory.cs`

---

## 4. Related Documents

- [UDP Protocol and Message Lifecycle](./udp-protocol-and-message-lifecycle.md)
- [Procedural Audio and Mesh Algorithms](../07-ALGORITHMS-AND-AI/procedural-audio-and-mesh-algorithms.md)
- [Speech Recognition and VAD Pipeline](../07-ALGORITHMS-AND-AI/speech-recognition-and-vad-pipeline.md)
