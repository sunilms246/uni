# Performance and Scalability

**Implementation Status:** `VERIFIED` (code-level performance design documented; no runtime profiler captures exist in repo)  
**Document Purpose:** Document performance-engineering controls implemented in Unity and Python, plus known bottlenecks and scaling limits.

---

## 1. Unity Simulation Performance Controls

| Area | Implemented Control | Source Reference |
|---|---|---|
| **Particle Ceilings** | Fire: `40` max (`28/s`), Smoke: `24` max (`9/s`), MCB Sparks: `80` max, MCB Smoke: `20` max, Extinguisher Spray: `120` max, Gas Leak Jet: `250` max. All particle renderers disable shadows (`ShadowCastingMode.Off`, `receiveShadows = false`). | `FireEmergencyBuilder.cs`, `ElectricMCBBoxBuilder.cs`, `FireExtinguisherInteraction.cs`, `GasLeakScenario.cs` |
| **Real-Time Lighting** | `FireLight`, `EmergencyRedLight`, and `SparkLight` all set `shadows = LightShadows.None` to avoid expensive per-frame point-light shadow cubemaps. | `FireEmergencyBuilder.cs`, `ElectricMCBBoxBuilder.cs` |
| **Beacon Flash Timing** | `FlashBeaconRoutine()` uses `WaitForSeconds` coroutine sleeps rather than per-frame polling when idle. | `FireEmergencySystem.cs` (L412–424) |
| **Procedural Mesh Rate Limiting** | `HoseRig` smooths anchors and limits `Rebuild()` to `maxRebuildsPerSecond = 30f` with `rebuildThreshold = 0.005f` movement gate. | `HoseRig.cs` (L28–35, L102–116) |
| **URP Quality Profiles** | Separate `Mobile_RPAsset` (`pixelLightCount: 2` in `QualitySettings`) and `PC_RPAsset` pipeline assets exist under `Assets/Settings/`. | `Assets/Settings/`, `ProjectSettings/QualitySettings.asset` |

---

## 2. Per-Frame Costs & Potential Bottlenecks Observed in Code

1. **`ScenarioProgressionManager.Update()` String Allocation:** Calls `UpdatePulseEffect()` → `UpdateObjectiveUI(pulseHex)` every frame, re-formatting RichText strings for 3 items + banner every frame (`ScenarioProgressionManager.cs` L97–107, L398–428).
2. **Repeated `GameObject.Find` Calls:** `FireExtinguisherInteraction.Update()` calls `ResolveReferences()` every frame (though individual fields are null-checked), and `GetFireAnchor()` calls `GameObject.Find("FireAnchor")` on every spray frame (`FireExtinguisherInteraction.cs` L179, L373, L572–581).
3. **Synchronous `UdpClient` Allocation on Send:** `VoiceHUDController.SendToPython()` creates and disposes `new UdpClient()` on every outbound packet (`VoiceHUDController.cs` L183).
4. **Python Disk I/O & Subprocess Spawning per TTS:** `speak_audio()` spawns a fresh `python -m piper` subprocess and writes/reads `out.wav` on every spoken reply (`voice_unity_bridge.py` L131–137), adding process-startup overhead compared to keeping a resident Piper voice model in memory.

---

## 3. Scalability Boundaries

- **Single-User Local Architecture:** Not designed for concurrent multi-user sessions, remote streaming, or server clustering.
- **CPU-Bound Whisper Inference:** `WhisperModel("tiny.en", device="cpu", compute_type="int8")` keeps memory/compute modest for a single local user without requiring CUDA GPU drivers.

---

## 4. Related Documents

- [Non-Functional Requirements](../02-REQUIREMENTS-AND-USERS/non-functional-requirements.md)
- [Known Issues and Technical Debt](../11-MAINTENANCE-AND-OPERATIONS/known-issues-and-technical-debt.md)
- [Future Enhancements and Roadmap](../11-MAINTENANCE-AND-OPERATIONS/future-enhancements-and-roadmap.md)
