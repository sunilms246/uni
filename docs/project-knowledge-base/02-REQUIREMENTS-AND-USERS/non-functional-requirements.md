# Non-Functional Requirements

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document performance, reliability, offline privacy, usability, maintainability, and compatibility characteristics observed in the implementation.

---

## 1. Performance & Real-Time Responsiveness

| Area | Implemented Behavior / Constraints | Source Reference |
|---|---|---|
| **Particle Budgets (VR/Desktop Predictability)** | Fire particle system capped at `maxParticles = 40` (`28/s`); Smoke capped at `maxParticles = 24` (`9/s`); MCB sparks capped at `maxParticles = 80`; Extinguisher spray capped at `120`; Gas leak jet capped at `250`. Shadows disabled on all particle renderers (`ShadowCastingMode.Off`) and hazard lights (`LightShadows.None`). | `FireEmergencyBuilder.cs`, `ElectricMCBBoxBuilder.cs`, `FireExtinguisherInteraction.cs`, `GasLeakScenario.cs` |
| **Procedural Mesh Throttling** | `HoseRig` caps mesh regeneration (`maxRebuildsPerSecond = 30f`), skips rebuilds when endpoint drift `< 0.005 m` (`rebuildThreshold`), and smooths anchors exponentially (`followSharpness = 50f`). | `HoseRig.cs` (L28–35, L97–117) |
| **Speech Recognition Latency** | Uses lightweight `tiny.en` Whisper model with `int8` CPU quantization, `beam_size=1`, and `2.5 s` audio chunks (`SR = 16000`) to run interactively on CPU without GPU. | `voice_unity_bridge.py` (L16–17, L187, L228) |
| **Main-Thread Safety** | `VoiceHUDController` reads UDP packets on a background daemon thread (`_receiveThread`) and pushes JSON strings into a lock-free `ConcurrentQueue<string>` drained on Unity's main `Update()` thread. | `VoiceHUDController.cs` (L50, L74–77, L143) |

---

## 2. Offline Operation & Privacy

- **Zero External Cloud Calls:** All speech recognition (`faster-whisper`), neural TTS (`piper-tts` with local `voices/en_US-lessac-medium.onnx`), and optional LLM inference (`ollama` `llama3.2:1b`) execute locally.
- **No Persistent Audio/PII Storage:** Microphone chunks are processed in RAM (`queue.Queue`, `numpy` arrays) and discarded; only the most recent TTS utterance overwrites `voice-safety-trainer/out.wav`.

---

## 3. Usability & Visual Legibility

- **Borderless High-Contrast HUD:** Both `ScenarioProgressionManager` and `VoiceHUDController` render pure text without opaque box panels, applying `Outline` (`2px–2.5px` black) and `Shadow` (`2.5px–3px` black) over a `1920x1080` `ScaleWithScreenSize` canvas so captions remain legible against dark walls and bright flames.
- **Cursor Management:** `WorkerController` locks and hides the cursor when enabled (`CursorLockMode.Locked`) and restores it on disable (`OnDisable`).

---

## 4. Maintainability & Idempotency

- **Idempotent Scene Builders:** Every Editor builder (`FireEmergencyBuilder`, `FireExtinguisherBuilder`, `ElectricMCBBoxBuilder`, `GasCylinderBuilder`, `FirstPersonCameraSetup`, `XBotWorkerSetup`, `PlayerAnimatorBuilder`) can be re-executed repeatedly via `Tools > Welding Training > Re-run Build Now` without creating duplicate GameObjects or materials.
- **Self-Healing Runtime Auto-Instantiation:** `ScenarioProgressionManager` and `GasLeakScenario` use `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]` so drills still function even if manually deleted from the scene hierarchy.

---

## 5. Portability & Compatibility

- **Unity Version:** `6000.6.2f1` (Unity 6) with Universal Render Pipeline `17.6.0` (`PC_RPAsset` and `Mobile_RPAsset` profiles present).
- **Input System:** Uses Unity Input System `1.20.0` (`activeInputHandler: 1` in `ProjectSettings.asset`, polling `Keyboard.current`, `Mouse.current`, `Gamepad.current`).
- **OS Target:** Windows (`StandaloneWindows64`, `run_voice_bridge.bat` batch script).

---

## 6. Related Documents

- [Functional Requirements](./functional-requirements.md)
- [Performance and Scalability](../09-TESTING-AND-QUALITY/performance-and-scalability.md)
- [Privacy and Voice Data Handling](../08-SECURITY-AND-PRIVACY/privacy-and-voice-data-handling.md)
