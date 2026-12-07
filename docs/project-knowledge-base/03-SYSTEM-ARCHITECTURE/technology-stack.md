# Technology Stack

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document every verified programming language, engine, rendering pipeline, package, AI/ML library, and tooling dependency with exact versions from project manifests.

---

## 1. Unity Simulation Client Stack

| Layer | Technology | Version / Value | Verification Source |
|---|---|---|---|
| **Game Engine** | Unity 6 | `6000.6.2f1` (`770e33f6875c`) | `ProjectSettings/ProjectVersion.txt` |
| **Scripting Language** | C# | LangVersion `9.0`, Target `netstandard2.1` | `WeldingTraining.PlayModeTests.csproj` |
| **Rendering Pipeline** | Universal Render Pipeline (`com.unity.render-pipelines.universal`) | `17.6.0` | `Packages/manifest.json` |
| **Input Handling** | Unity Input System (`com.unity.inputsystem`) | `1.20.0` (`activeInputHandler: 1`) | `Packages/manifest.json`, `ProjectSettings/ProjectSettings.asset` |
| **UI Framework** | Unity uGUI (`com.unity.ugui`) | `2.6.0` | `Packages/manifest.json` |
| **AI Navigation** | `com.unity.ai.navigation` | `2.0.14` | `Packages/manifest.json` |
| **Timeline / Visual Scripting** | `com.unity.timeline` / `com.unity.visualscripting` | `6.6.0` / `1.9.12` | `Packages/manifest.json` |
| **Test Framework** | `com.unity.test-framework` (NUnit `2.1.0` in lockfile) | `1.8.0` | `Packages/manifest.json` |
| **IDE Integrations** | Visual Studio (`com.unity.ide.visualstudio`), Rider (`com.unity.ide.rider`) | `2.0.26`, `3.0.38` | `Packages/manifest.json` |
| **MCP Automation** | CoplayDev Unity MCP (`com.coplaydev.unity-mcp`) | `v10.0.0` (git) | `Packages/manifest.json` |
| **Networking (IPC)** | `.NET System.Net.Sockets.UdpClient` + `UnityEngine.JsonUtility` | .NET Standard 2.1 | `Assets/Scripts/VoiceHUDController.cs` |

---

## 2. Python Voice Safety Trainer Stack (`voice-safety-trainer/`)

| Layer | Technology | Details | Verification Source |
|---|---|---|---|
| **Language & Runtime** | Python (recommended `3.11` per `README.md`) | Executed via `voice-safety-trainer\venv` | `voice-safety-trainer/README.md`, `run_voice_bridge.bat` |
| **Speech-to-Text (STT)** | `faster-whisper` (`WhisperModel`) | Model `"tiny.en"`, `device="cpu"`, `compute_type="int8"`, Silero VAD filter | `voice-safety-trainer/requirements.txt`, `voice_unity_bridge.py` |
| **Text-to-Speech (TTS)** | `piper-tts` (`python -m piper`) | Voice `"en_US-lessac-medium"` (`voices/en_US-lessac-medium.onnx`, ~63.2 MB) | `voice-safety-trainer/requirements.txt`, `voice-safety-trainer/voices/` |
| **Audio I/O & DSP** | `sounddevice`, `numpy`, stdlib `wave` | `16000 Hz` mono `float32` input; `int16` WAV playback; RMS energy calculation | `voice_unity_bridge.py`, `requirements.txt` |
| **Local LLM (Standalone Variants Only)** | `ollama` Python client | Model `"llama3.2:1b"` (used in `assistant.py`, `training.py`, `live.py`; **not** used in `voice_unity_bridge.py`) | `assistant.py`, `training.py`, `live.py`, `requirements.txt` |
| **IPC & Concurrency** | stdlib `socket` (UDP), `json`, `threading`, `queue`, `subprocess`, `re` | UDP ports `5005` (in) and `5006` (out) | `voice_unity_bridge.py` |

---

## 3. Build, Audio Generation & Version Control Tooling

- **Alarm Audio Generator:** Python 3 stdlib (`math`, `struct`, `wave`) in `Assets/Audio/make_alarm.py`.
- **Launcher:** Windows Batch (`voice-safety-trainer/run_voice_bridge.bat`).
- **Version Control:** Git (branch `main`, remote `origin` = `https://github.com/sunilms246/uni.git`), plus Unity Collab Proxy (`2.13.6`).

---

## 4. Related Documents

- [Dependency Reference](../12-REFERENCE-AND-APPENDICES/dependency-reference.md)
- [System Requirements](../10-INSTALLATION-AND-DEPLOYMENT/system-requirements.md)
- [Unity and Python Dependencies](../10-INSTALLATION-AND-DEPLOYMENT/unity-and-python-dependencies.md)
