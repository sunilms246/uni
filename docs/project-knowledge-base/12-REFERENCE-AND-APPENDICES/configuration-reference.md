# Configuration Reference

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Consolidate all Unity ProjectSettings, serialized Inspector parameters, Python bridge constants, and local configuration files.

---

## 1. Unity Project & Engine Settings (`ProjectSettings/`)

| Setting | Value | File |
|---|---|---|
| Unity Version | `6000.6.2f1` (`770e33f6875c`) | `ProjectSettings/ProjectVersion.txt` |
| `productName` / `companyName` / `bundleVersion` | `Mynew` / `DefaultCompany` / `0.1.0` | `ProjectSettings/ProjectSettings.asset` |
| `defaultScreenWidth` × `defaultScreenHeight` | `1024` × `768` | `ProjectSettings/ProjectSettings.asset` |
| `m_ActiveColorSpace` | `1` (Linear) | `ProjectSettings/ProjectSettings.asset` |
| `activeInputHandler` | `1` (Input System Package) | `ProjectSettings/ProjectSettings.asset` |
| `apiCompatibilityLevel` | `6` (.NET Standard 2.1) | `ProjectSettings/ProjectSettings.asset` |
| Enabled Build Scenes | `Assets/Scenes/SampleScene.unity` (`enabled: 1`) | `ProjectSettings/EditorBuildSettings.asset` |
| `m_Gravity` | `(0, -9.81, 0)` | `ProjectSettings/DynamicsManager.asset` |
| `m_QueriesHitTriggers` | `1` | `ProjectSettings/DynamicsManager.asset` |
| `m_CurrentQuality` | `1` (PC/High) | `ProjectSettings/QualitySettings.asset` |
| `VR Device Disabled` | `False` (no XR package installed) | `ProjectSettings/XRSettings.asset` |

---

## 2. Runtime Script Configuration (`SampleScene.unity` & Defaults)

| Script | Parameter | C# Default | Scene Value |
|---|---|---|---|
| `ScenarioProgressionManager` | `initialDrillDelay` / `delayBetweenDrills` | `2.0f` / `4.0f` | `2` / `4` |
| `VoiceHUDController` | `listenPort` / `sendPort` / `pythonHost` | `5006` / `5005` / `"127.0.0.1"` | `5006` / `5005` / `"127.0.0.1"` |
| `VoiceHUDController` | `playerCaptionDuration` / `systemCaptionDuration` | `5.0f` / `7.5f` | `5.0` / `7.5` |
| `FireExtinguisherInteraction` | `pickupRange` / `extinguishDuration` | `2.5f` / `1.6f` | `2.5` / **`2.2`** |
| `FireExtinguisherInteraction` | `maxExtinguishDistance` / `maxExtinguishAngle` | `10f` / `55f` | *(Clamped `>=12f`, `>=65f` in code)* |
| `EmergencyButtonPress` | `pressRange` / `editorClickRadius` | `3f` / `0.12f` | `3` / `0.12` |
| `FireEmergencySystem` | `flashesPerSecond` / `flashDutyCycle` / `startActive` | `1f` / `0.45f` / `false` | `1` / `0.45` / `0` |
| `TorchPickup` | `pickupRange` / `fireIgnitionDelay` | `3f` / `3.5f` | **`2`** / **`10`** |
| `GasLeakScenario` | `rackInteractRange` / `gasHissVolume` | `2.4f` / `0.85f` | `2.4` / `0.85` |
| `ElectricMCBBox` | `minInterval` / `maxInterval` / `hazardRange` / `interactionRange` | `2.2f` / `5.8f` / `1.1f` / `2.2f` | `2.2` / `5.8` / `1.1` / `2.2` |
| `WorkerController` | `walkSpeed` / `runSpeed` / `acceleration` / `gravity` | `2.4f` / `4.6f` / `16f` / `-18f` | `2.4` / `4.6` / `16` / `-18` |

---

## 3. Python Bridge Configuration (`voice-safety-trainer/voice_unity_bridge.py`)

- `SR = 16000`, `CHUNK_SEC = 2.5`, `VOICE = "en_US-lessac-medium"`, `PORT_IN = 5005`, `PORT_OUT = 5006`, `UNITY_IP = "127.0.0.1"`, `NOISE_GATE_RMS = 0.015`.
- Whisper: `WhisperModel("tiny.en", device="cpu", compute_type="int8")`, `vad_filter=True` (`threshold=0.55`, `min_speech_duration_ms=350`, `min_silence_duration_ms=500`, `speech_pad_ms=200`).

---

## 4. Local Tooling Config (`opencode.json`)

- Configures `"unityMCP"` at `"http://127.0.0.1:8080/mcp"` (`enabled: true`).

---

## 5. Related Documents

- [Scene and Asset Schema](../05-DATABASE-AND-APIS/scene-and-asset-schema.md)
- [Secrets and Environment Security](../08-SECURITY-AND-PRIVACY/secrets-and-environment-security.md)
