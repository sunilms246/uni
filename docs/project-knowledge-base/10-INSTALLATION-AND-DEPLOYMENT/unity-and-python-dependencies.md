# Unity and Python Dependencies

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document exact Unity packages (`Packages/manifest.json`) and Python packages (`voice-safety-trainer/requirements.txt`).

---

## 1. Unity Packages (`Packages/manifest.json`)

### Functional & Editor Packages
| Package ID | Version / Source | Purpose in `Mynew` |
|---|---|---|
| `com.unity.render-pipelines.universal` | `17.6.0` | URP rendering, Lit & Particles/Unlit shaders, Volume profiles |
| `com.unity.inputsystem` | `1.20.0` | Keyboard, Mouse, Gamepad input (`activeInputHandler: 1`) |
| `com.unity.ugui` | `2.6.0` | Runtime `Canvas`, `Text`, `Outline`, `Shadow`, `CanvasScaler` HUDs |
| `com.unity.test-framework` | `1.8.0` | NUnit test runner support |
| `com.coplaydev.unity-mcp` | `https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#v10.0.0` | Unity MCP server integration |
| `com.unity.ai.navigation` | `2.0.14` | Navigation package (installed; no NavMesh agents used in scripts) |
| `com.unity.timeline` | `6.6.0` | Timeline package |
| `com.unity.visualscripting` | `1.9.12` | Visual Scripting package |
| `com.unity.collab-proxy` | `2.13.6` | Unity Version Control / Collab proxy |
| `com.unity.ide.rider` | `3.0.38` | JetBrains Rider integration |
| `com.unity.ide.visualstudio` | `2.0.26` | Visual Studio `.csproj`/`.slnx` generator |

*(Plus 36 standard `com.unity.modules.*` engine modules in `Packages/manifest.json`.)*

---

## 2. Python Dependencies (`voice-safety-trainer/requirements.txt`)

| Package | Version Constraint | Usage |
|---|---|---|
| `faster-whisper` | Unpinned | Local CTranslate2 Whisper STT (`tiny.en`, `int8`) + Silero VAD |
| `sounddevice` | Unpinned | PortAudio microphone capture & WAV speaker playback |
| `numpy` | Unpinned | Audio array concatenation, RMS calculation, `int16` buffer conversion |
| `ollama` | Unpinned | Local LLM chat (`llama3.2:1b`) for `assistant.py`, `training.py`, `live.py` |
| `piper-tts` | Unpinned | Local ONNX neural TTS (`python -m piper`) |

---

## 3. Related Documents

- [Dependency Reference](../12-REFERENCE-AND-APPENDICES/dependency-reference.md)
- [Installation Guide](./installation-guide.md)
- [Technology Stack](../03-SYSTEM-ARCHITECTURE/technology-stack.md)
