# System Context

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Describe how `Mynew` interacts with external actors, OS hardware devices, local tools, and runtime boundaries.

---

## 1. System Context Diagram

```mermaid
flowchart TB
    Trainee["Human Trainee / Operator"]
    OSAudioIn["Windows Microphone Input\n(16 kHz Mono via sounddevice)"]
    OSAudioOut["Windows Speakers / Headset\n(Unity Audio + Piper TTS WAV)"]
    Display["Desktop Display\n(Unity URP 3D Viewport + uGUI HUD)"]
    InputHW["Keyboard, Mouse, Gamepad\n(Unity Input System 1.20.0)"]

    subgraph Mynew["Mynew System (Local Workstation)"]
        Unity["Unity 6 Runtime / Editor\n(SampleScene.unity)"]
        PyBridge["voice-safety-trainer\n(voice_unity_bridge.py)"]
    end

    Ollama["Optional Local Ollama Server\n(llama3.2:1b — standalone scripts only)"]
    UnityMCP["Optional Unity MCP Client\n(http://127.0.0.1:8080/mcp via opencode.json)"]

    Trainee --> InputHW --> Unity
    Trainee --> OSAudioIn --> PyBridge
    Unity --> Display --> Trainee
    Unity --> OSAudioOut --> Trainee
    PyBridge --> OSAudioOut
    Unity <-->|"Local UDP Loopback (5005 / 5006)"| PyBridge
    PyBridge -.->|"Used only by assistant.py / training.py / live.py"| Ollama
    UnityMCP -.->|"Dev-time Editor automation"| Unity
```

---

## 2. External Interfaces

| External Actor / System | Interface / Protocol | Direction | Purpose | Source Reference |
|---|---|---|---|---|
| **Trainee (Desktop Inputs)** | Unity Input System (`Keyboard.current`, `Mouse.current`, `Gamepad.current`) | Inbound to Unity | Movement, camera look, tool pickup/spray, hazard isolation, mute (`V`), reset (`R`). | `WorkerController.cs`, `TorchPickup.cs`, `FireExtinguisherInteraction.cs`, `GasLeakScenario.cs`, `ElectricMCBBox.cs`, `VoiceHUDController.cs`, `ScenarioProgressionManager.cs` |
| **Microphone Hardware** | `sounddevice.InputStream` (`16000 Hz`, 1 channel, `float32`) | Inbound to Python | Continuous speech capture for `faster-whisper`. | `voice_unity_bridge.py` (L198) |
| **Audio Output Hardware** | Unity `AudioSource` + Python `sounddevice.play` | Outbound to User | Spatial 3D alarms, gas hiss, electrical arcs, spray hiss; spoken AI TTS (`en_US-lessac-medium`). | `FireEmergencySystem.cs`, `GasLeakScenario.cs`, `ElectricMCBBox.cs`, `voice_unity_bridge.py` (L138) |
| **Unity MCP (`com.coplaydev.unity-mcp`)** | HTTP MCP (`http://127.0.0.1:8080/mcp`) | Dev-time Editor | AI/IDE Editor inspection and automation (`opencode.json`). | `Packages/manifest.json`, `opencode.json` |
| **Ollama Local LLM** | `ollama.chat` (`llama3.2:1b`) | Optional Standalone | Conversational tips & training coaching in `assistant.py`, `training.py`, `live.py`. | `voice-safety-trainer/assistant.py`, `training.py`, `live.py` |

---

## 3. Related Documents

- [System Architecture](./system-architecture.md)
- [Project Boundaries](../01-PROJECT-FOUNDATION/project-boundaries.md)
- [Third-Party Integrations](../07-ALGORITHMS-AND-AI/model-evaluation-and-limitations.md)
