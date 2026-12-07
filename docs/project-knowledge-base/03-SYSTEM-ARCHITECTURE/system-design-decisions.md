# System Design Decisions

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Capture verified architectural and engineering decisions, their documented rationales from code comments, and observed trade-offs.

---

## 1. Verified Design Decisions

### DD-01: Sequential Single-Hazard Progression (`ScenarioProgressionManager`)
- **Decision:** Enforce strictly **one active emergency at a time** (`Fire` → `Gas` → `Electrical`), with `2.0 s` startup delay and `4.0 s` inter-drill delay.
- **Evidence:** `ScenarioProgressionManager.cs` summary comment ("Enforces strictly ONE emergency at a time"); `TorchPickup.UpdateHeldTorchHazard()` and `GasLeakScenario.Update()` both explicitly defer to `ScenarioProgressionManager` (`if (ScenarioProgressionManager.Instance == null)` and comment on L348–349).
- **Trade-off:** Prevents trainee overload and key/prompt collisions, at the cost of disabling organic simultaneous hazards unless `ScenarioProgressionManager` is absent.

### DD-02: Dedicated `HeadPivot` Empty Instead of Animated Head Bone (`FirstPersonCameraSetup`)
- **Decision:** Parent `Main Camera` (`nearClipPlane = 0.02`) to an empty `Worker/HeadPivot` at `Y = 1.66 m` and disable `WorkerFollowCamera`.
- **Evidence:** `FirstPersonCameraSetup.cs` (L11–20): explains that parenting to `mixamorig:Head` would cause camera jitter from Animator clips and make `WorkerController` fight the Animator over the same transform. Materials use `"Cull Back"` so the camera inside the head looks cleanly outward.

### DD-03: Borderless Movie-Style Subtitles & Pure-Text Objectives HUD
- **Decision:** Render all HUD elements (`VoiceHUDController`, `ScenarioProgressionManager`) as borderless text with heavy black `Outline` and `Shadow` on `ScaleWithScreenSize` (`1920x1080`) canvases, explicitly removing older box/card panels (`CleanOldUI()`).
- **Evidence:** `VoiceHUDController.cs` (L17–23, L119–131), `ScenarioProgressionManager.cs` (L319–324).

### DD-04: UDP Loopback Socket Instead of HTTP/WebSocket or Named Pipes
- **Decision:** Use lightweight connectionless UDP JSON packets on `127.0.0.1:5005` / `5006` with a background receiver thread + `ConcurrentQueue<string>`.
- **Evidence:** `VoiceHUDController.cs` (L47–50, L137–192), `voice_unity_bridge.py` (L76–88).
- **Trade-off:** Zero handshake overhead and resilient if either process starts/restarts independently; no guaranteed delivery or encryption (acceptable on local loopback).

### DD-05: Deterministic Keyword Rules Over LLM in Live Unity Bridge
- **Decision:** `voice_unity_bridge.py` uses `EMERGENCY_RULES` keyword matching instead of `ollama` (`llama3.2:1b`), unlike `assistant.py` and `training.py`.
- **Evidence:** `voice_unity_bridge.py` (L35–73, L147–153): *"Only respond when a relevant question, hazard, or safety topic is spoken"*.
- **Trade-off:** Eliminates LLM inference latency and hallucination risk during real-time emergency drills, at the cost of fixed scripted replies.

### DD-06: Three-Layer Acoustic & Hallucination Filter in STT
- **Decision:** Gate audio at `RMS >= 0.015`, enable Silero VAD (`threshold=0.55`, `min_speech_duration_ms=350`, `min_silence_duration_ms=500`), and drop 20 known Whisper noise phrases (`NOISE_HALLUCINATIONS`).
- **Evidence:** `voice_unity_bridge.py` (L23–32, L220–246).

### DD-07: Idempotent Procedural Builders + Procedural Audio/Meshes
- **Decision:** Construct complex props (`FireExtinguisher`, `ElectricMCBBox`, `GasBottle_*`, `HoseRig`, `EmergencyButton`, `PlayerAnimator.controller`) and synthesize sound clips (`ElectricMCBBox`, `GasLeakScenario`, `FireExtinguisherInteraction`, `make_alarm.py`) via code.
- **Evidence:** `FireEmergencyBuilder.cs` (L14–21), `FireExtinguisherBuilder.cs` (L17–24), `PlayerAnimatorBuilder.cs` (L17–21).

---

## 2. Related Documents

- [Architecture Decision Records](../12-REFERENCE-AND-APPENDICES/architecture-decision-records.md)
- [System Architecture](./system-architecture.md)
- [Known Issues and Technical Debt](../11-MAINTENANCE-AND-OPERATIONS/known-issues-and-technical-debt.md)
