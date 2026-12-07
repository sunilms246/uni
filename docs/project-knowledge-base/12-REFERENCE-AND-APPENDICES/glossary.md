# Glossary

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Define domain, Unity, and AI/voice terminology used across the `Mynew` codebase and knowledge base.

---

## Domain & Simulation Terms

- **PASS Protocol:** Standard fire-extinguisher procedure referenced in `ScenarioProgressionManager`, `FireEmergencySystem`, and `voice_unity_bridge.py`: **P**ull the pin, **A**im at the base of the fire, **S**queeze the lever/trigger, **S**weep side to side.
- **MCB (Miniature Circuit Breaker):** Wall-mounted 415V 3-phase electrical distribution box (`ElectricMCBBox`) simulated in Scenario 3.
- **Acetylene / Argon / CO2 Cylinders:** Three pressurized gas bottles mounted on `GasBottleRack` (`GasCylinderBuilder.cs`); the Acetylene fuel hose (`GasBottle_Acetylene_Hose`) detaches in Scenario 2.
- **WeldingTrainingRoom:** Top-level parent GameObject in `SampleScene.unity` containing the workshop walls, floor, props, `Worker`, and scenario managers.

## Unity & Graphics Terms

- **URP (Universal Render Pipeline):** Unity's scriptable render pipeline (`17.6.0`), configured via `PC_RPAsset` / `Mobile_RPAsset` and `UniversalRenderPipelineGlobalSettings`.
- **`HeadPivot`:** Empty transform at `Y = 1.66 m` under `Worker` holding `Main Camera` for jitter-free first-person look (`FirstPersonCameraSetup.cs`).
- **`HoseRig` / `TubeMeshFactory`:** Dynamic Catmull-Rom spline mesh generator connecting cylinder outlets to `Torch_Hose_Inlet` (or `DetachedHoseNozzle`).
- **`[InitializeOnLoad]` / `[RuntimeInitializeOnLoadMethod]`:** Unity attributes triggering automatic Editor setup (`WeldingTrainingAutoBuild`) or automatic Play-mode singleton attachment (`ScenarioProgressionManager`, `GasLeakScenario`).

## Voice AI & IPC Terms

- **`faster-whisper`:** CTranslate2-accelerated Whisper speech-to-text inference engine running `tiny.en` (`int8`, CPU) in `voice-safety-trainer/`.
- **Silero VAD:** Voice Activity Detection filter enabled inside `WhisperModel.transcribe(vad_filter=True)` to skip non-speech segments.
- **Noise Gate (`NOISE_GATE_RMS`):** Amplitude threshold (`0.015` RMS) filtering quiet ambient audio before Whisper runs.
- **`piper-tts`:** Local ONNX neural text-to-speech engine (`en_US-lessac-medium.onnx`) producing `out.wav`.
- **`ollama` (`llama3.2:1b`):** Local LLM inference server used by standalone/legacy scripts (`assistant.py`, `training.py`, `live.py`), **not** by `voice_unity_bridge.py`.
- **UDP Ports `5005` / `5006`:** Localhost JSON datagram channels (`5005` Unity → Python; `5006` Python → Unity).

---

## Related Documents

- [Project Overview](../01-PROJECT-FOUNDATION/project-overview.md)
- [Configuration Reference](./configuration-reference.md)
- [Source Code Reference](./source-code-reference.md)
