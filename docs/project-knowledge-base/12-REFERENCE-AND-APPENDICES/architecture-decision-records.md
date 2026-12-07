# Architecture Decision Records (ADRs)

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Formalize key architectural decisions inferred and verified from the `Mynew` codebase in standard ADR format.

---

### ADR-001: Decoupled Local UDP Process for Voice AI (`voice_unity_bridge.py` ↔ `VoiceHUDController.cs`)
- **Status:** Accepted / Implemented
- **Context:** Unity runs a single-threaded C# game loop requiring steady frame pacing, while Whisper STT + Piper TTS require Python native runtimes (`ctranslate2`, `onnxruntime`, `sounddevice`).
- **Decision:** Run Python as a separate OS process communicating via localhost UDP JSON (`5005`/`5006`) and a Unity `ConcurrentQueue<string>`.
- **Consequences:** Unity never stalls on AI inference and remains playable standalone if the voice bridge is offline; requires launching `run_voice_bridge.bat` separately.

### ADR-002: Deterministic Keyword Rules Over Live LLM in `voice_unity_bridge.py`
- **Status:** Accepted / Implemented (superseding `assistant.py` / `training.py` for live Unity HUD)
- **Context:** Real-time emergency drills require fast, predictable, accurate safety protocols (PASS, valve shutoff, MCB isolation) without LLM hallucinations or `ollama` startup overhead.
- **Decision:** `voice_unity_bridge.py` uses `EMERGENCY_RULES` keyword matching + 3-stage noise/VAD/hallucination filtering, reserving `ollama` (`llama3.2:1b`) for standalone scripts.
- **Consequences:** Zero external server dependency (`ollama` not needed for live bridge); replies are fixed until `EMERGENCY_RULES` is expanded.

### ADR-003: Sequential Single-Hazard Orchestration (`ScenarioProgressionManager`)
- **Status:** Accepted / Implemented (`88998f7`)
- **Context:** Earlier scripts (`TorchPickup` hold timer, `GasLeakScenario` random timer) could trigger hazards unpredictably or concurrently.
- **Decision:** Centralize drill progression in `ScenarioProgressionManager` (`Fire` → `Gas` → `Electrical`), auto-instantiated via `[RuntimeInitializeOnLoadMethod]`.
- **Consequences:** Predictable training sequence and clean HUD checklist; disables `TorchPickup` auto-ignition timer whenever the manager is active.

### ADR-004: Idempotent Code-Driven Scene & Material Builders (`Assets/Editor/WeldingTraining/`)
- **Status:** Accepted / Implemented
- **Context:** Workshop hardware (3 gas cylinders, hoses, fire extinguisher, MCB panel, emergency button/beacon, Mixamo rig) requires precise part hierarchies and URP materials.
- **Decision:** Generate and wire assemblies in idempotent C# Editor builders orchestrated by `WeldingTrainingAutoBuild` (`[InitializeOnLoad]`).
- **Consequences:** Eliminates missing asset drift and supports one-click rebuilds; couples runtime `GameObject.Find` names to builder names.

### ADR-005: `HeadPivot` Empty for First-Person Camera (`FirstPersonCameraSetup`)
- **Status:** Accepted / Implemented
- **Context:** Parenting `Main Camera` to `mixamorig:Head` caused animation sway jitter and transform conflicts with `WorkerController`.
- **Decision:** Parent `Main Camera` to `Worker/HeadPivot` (`Y = 1.66 m`, `nearClip = 0.02`), disable `WorkerFollowCamera`, and rely on backface culling (`"Cull Back"`).
- **Consequences:** Clean mouse-look while retaining full Mixamo body animation visible when looking down.

---

## Related Documents

- [System Design Decisions](../03-SYSTEM-ARCHITECTURE/system-design-decisions.md)
- [Release History and Open Questions](./release-history-and-open-questions.md)
