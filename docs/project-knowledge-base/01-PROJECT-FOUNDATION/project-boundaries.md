# Project Boundaries

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Define the technical, network, hardware, and operational boundaries of the `Mynew` system.

---

## 1. System & Runtime Boundaries

```mermaid
flowchart TB
    subgraph Boundary["Local Workstation Boundary (127.0.0.1)"]
        subgraph UnityProc["Unity 6 Process (Mynew)"]
            Scene["SampleScene.unity"]
            UI["uGUI Overlays (Canvas 95 & 100)"]
            AudioOut["Unity AudioSource (3D Spatial & Alarm)"]
        end
        subgraph PyProc["Python 3.11 Process (voice-safety-trainer)"]
            Mic["sounddevice InputStream (16 kHz)"]
            Whisper["faster-whisper CPU int8"]
            Piper["piper-tts CLI -> out.wav -> sounddevice"]
        end
        UnityProc <-->|"UDP JSON Loopback (5005 / 5006)"| PyProc
    end

    Human["Trainee (Desktop Inputs + Headset/Mic)"] <--> UnityProc
    Human <--> PyProc
    Ollama["Optional Local Ollama Daemon (11434)\n(Only used by assistant.py / training.py / live.py)"] -.->|"Not used by voice_unity_bridge.py"| PyProc
```

---

## 2. Explicit Operational Boundaries

| Boundary Type | Specification | Source Evidence |
|---|---|---|
| **Deployment Boundary** | Single-machine Windows desktop (`StandaloneWindows64` build target in `WeldingTraining.PlayModeTests.csproj`; `.bat` launcher for Python). | `voice-safety-trainer/run_voice_bridge.bat`, `WeldingTraining.PlayModeTests.csproj` |
| **Network Boundary** | Localhost loopback UDP only (`pythonHost = "127.0.0.1"`, `sendPort = 5005`, `listenPort = 5006`). Python binds `0.0.0.0:5005` and updates `UNITY_IP` dynamically from sender `addr[0]`. | `VoiceHUDController.cs` (L28–30), `voice_unity_bridge.py` (L19–21, 81, 161) |
| **Persistence Boundary** | Zero runtime database or file persistence of trainee scores/sessions. All drill states (`DrillState`) reset when Play mode stops or `R` is pressed. | `ScenarioProgressionManager.cs` |
| **Authentication Boundary** | Zero user accounts, login screens, or role-based access control. Any operator at the workstation has full access. | `Assets/Scripts/*.cs` |
| **Audio Input/Output Boundary** | Unity plays 3D spatial hazard/tool audio (`AudioSource`); Python independently captures microphone (`sounddevice.InputStream`) and plays TTS (`sounddevice.play`). | `voice_unity_bridge.py` (L138, 198) |
| **Editor Tooling Boundary** | `Assets/Editor/` scripts execute only inside the Unity Editor (`UnityEditor` namespace) and are excluded from player builds; `opencode.json` configures optional MCP server on `http://127.0.0.1:8080/mcp`. | `Assets/Editor/WeldingTraining/*.cs`, `opencode.json` |
| **Ignored Duplicate Workspace Boundary** | `/My project/` exists on disk but is explicitly excluded via `.gitignore` as a duplicate/nested project. | `.gitignore` (L77) |

---

## 3. Source-Code References

- `Assets/Scripts/VoiceHUDController.cs`
- `voice-safety-trainer/voice_unity_bridge.py`
- `voice-safety-trainer/run_voice_bridge.bat`
- `.gitignore`
- `opencode.json`

---

## 4. Related Documents

- [System Context](../03-SYSTEM-ARCHITECTURE/system-context.md)
- [Network and IPC Security](../08-SECURITY-AND-PRIVACY/network-and-ipc-security.md)
- [Project Scope](./project-scope.md)
