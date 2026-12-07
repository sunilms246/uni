# Project Vision and Mission

**Implementation Status:** `VERIFIED` (synthesized from codebase implementation, `voice-safety-trainer/README.md`, and `voice-safety-trainer/VOICE_INTEGRATION_GUIDE.md`)  
**Document Purpose:** Define the overarching vision, mission, and guiding engineering principles observed across the `Mynew` simulator.

---

## 1. Vision

Deliver an **accessible, completely offline, voice-augmented virtual welding safety training environment** where industrial and construction trainees can experience realistic multi-hazard emergencies, practice standard operating procedures (such as PASS firefighting, cylinder isolation, and electrical lockout/isolation), and interact naturally through spoken language without cloud dependencies or physical hazard exposure.

---

## 2. Mission

1. **Simulate High-Risk Welding Bay Hazards Safely:** Provide visually and aurally convincing simulations of fire outbreaks, pressurized acetylene hose detachments, and 415V electrical arc faults inside a structured workshop (`WeldingTrainingRoom`).
2. **Enforce Disciplined Sequential Response:** Ensure trainees focus on and resolve one emergency at a time through `ScenarioProgressionManager`, tracking completion visually via an objective checklist and spoken feedback.
3. **Provide Real-Time Offline Voice Guidance:** Combine local speech recognition (`faster-whisper`), local neural TTS (`piper-tts`), and local LLM coaching variants (`ollama` / `llama3.2:1b` in standalone scripts) so training stations operate without internet access or external API keys.
4. **Maintain Deterministic Scene Reproducibility:** Author equipment, lighting, particles, materials, and rigs via idempotent C# Editor builders (`Assets/Editor/WeldingTraining/`) rather than fragile manual scene edits alone.

---

## 3. Core Engineering Principles Observed in Source Code

- **Offline-First AI:** `voice_unity_bridge.py` runs `WhisperModel("tiny.en", device="cpu", compute_type="int8")` and `piper` locally with `voices/en_US-lessac-medium.onnx` (`voice-safety-trainer/voice_unity_bridge.py`).
- **Idempotent Procedural Authoring:** Builders (`FireEmergencyBuilder`, `FireExtinguisherBuilder`, `ElectricMCBBoxBuilder`, `GasCylinderBuilder`) look up existing GameObjects by name and update them cleanly without creating duplicates (`Assets/Editor/WeldingTraining/`).
- **Non-Destructive Simulation Layer:** `FireEmergencySystem.cs` explicitly keeps fire/smoke as a visual and audio overlay so gas cylinders and room props are never destroyed or displaced.
- **Procedural Audio & Geometry Independence:** Audio clips (`FireExtinguisherInteraction.GenerateExtinguisherHissClip`, `GasLeakScenario.GenerateHighPressureHissClip`, `ElectricMCBBox.GenerateAudioClips`, `Assets/Audio/make_alarm.py`) and tube meshes (`TubeMeshFactory.cs`, `HoseRig.cs`) are synthesized in code, minimizing external binary asset dependencies.

---

## 4. Source-Code References

- `voice-safety-trainer/README.md`
- `voice-safety-trainer/VOICE_INTEGRATION_GUIDE.md`
- `Assets/Scripts/ScenarioProgressionManager.cs`
- `Assets/Scripts/FireEmergencySystem.cs`
- `Assets/Editor/WeldingTraining/WeldingTrainingAutoBuild.cs`

---

## 5. Related Documents

- [Project Overview](./project-overview.md)
- [Problem Statement](./problem-statement.md)
- [Project Objectives](./project-objectives.md)
- [System Design Decisions](../03-SYSTEM-ARCHITECTURE/system-design-decisions.md)
