# System Architecture

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Detail the complete runtime and build-time architecture of `Mynew`, covering both the Unity 6 simulation client and the Python voice safety service.

---

## 1. Architecture Style

`Mynew` follows a **decoupled dual-process local client–bridge architecture**:
1. **Interactive 3D Simulation Client (Unity 6 / URP / C#):** Owns 3D rendering, physics/collision, player locomotion, procedural hoses, hazard state machines, spatial audio, and screen-space HUD overlays.
2. **Asynchronous Offline AI Voice Daemon (Python 3.11):** Owns microphone capture, acoustic noise gating, Whisper STT transcription, safety intent matching, and Piper TTS audio playback.
3. **Fire-and-Forget UDP JSON IPC:** Both processes run independently on `127.0.0.1` (ports `5005` and `5006`) so Unity never blocks its frame loop on AI inference and can run cleanly even if the Python bridge is offline.

---

## 2. Full System Architecture Diagram

```mermaid
flowchart TB
    subgraph UnityProcess["Unity 6 Client (Assembly-CSharp)"]
        subgraph Orchestration["Scenario & HUD Layer"]
            SPM["ScenarioProgressionManager\n(Singleton + Auto-Init)"]
            VHC["VoiceHUDController\n(UDP Thread + ConcurrentQueue)"]
            FAP["FireAlarmPromptUI\n(Interaction Prompts)"]
        end

        subgraph Player["Player & Equipment Layer"]
            WC["WorkerController\n(CharacterController + Animator)"]
            WPW["WorkerProceduralWalk\n(Fallback)"]
            WFC["WorkerFollowCamera\n(Disabled in 1st Person)"]
            TP["TorchPickup"]
            FEI["FireExtinguisherInteraction"]
        end

        subgraph Hazards["Hazard Simulation Layer"]
            FES["FireEmergencySystem\n(+ EmergencyButtonPress)"]
            FPT["FireProximityTrigger\n(Unattached in Scene)"]
            GLS["GasLeakScenario\n(+ HoseRig + TubeMeshFactory)"]
            MCB["ElectricMCBBox"]
        end

        SPM --> FES
        SPM --> GLS
        SPM --> MCB
        SPM --> VHC
        FEI -->|"OnFireOutbreakCompleted"| SPM
        GLS -->|"OnGasLeakCompleted"| SPM
        MCB -->|"OnElectricalHazardCompleted"| SPM
        FEI --> FES
        FEI --> TP
        TP --> FAP
        FEI --> FAP
        GLS --> FAP
        MCB --> FAP
        EmergencyButtonPress --> FES
        EmergencyButtonPress --> FAP
    end

    subgraph EditorLayer["Unity Editor Build Pipeline (Assembly-CSharp-Editor)"]
        Auto["WeldingTrainingAutoBuild\n([InitializeOnLoad])"]
        Builders["XBotWorkerSetup, GasCylinderBuilder,\nFirstPersonCameraSetup, FireExtinguisherBuilder,\nFireEmergencyBuilder, ElectricMCBBoxBuilder,\nVoiceHUDSetup, GasLeakSetup, ScenarioProgressionSetup"]
        Anim["MixamoAnimationImporter + PlayerAnimatorBuilder"]
        Auto --> Builders
        Auto --> Anim
    end

    subgraph PythonProcess["Python Voice Safety Bridge (voice_unity_bridge.py)"]
        UDPIn["UDP Socket Bind 0.0.0.0:5005"]
        Mic["sounddevice InputStream (16 kHz)"]
        Whisper["faster-whisper tiny.en int8 + VAD"]
        Rules["EMERGENCY_RULES Matcher"]
        Piper["piper-tts subprocess -> out.wav -> sounddevice"]

        Mic --> Whisper --> Rules --> Piper
        UDPIn -->|"speak / ping / toggle_mute"| Piper
    end

    VHC <-->|"UDP JSON (5005 / 5006)"| UDPIn
    EditorLayer -.->|"Builds & wires SampleScene.unity"| UnityProcess
```

---

## 3. Architectural Layers

| Layer | Assemblies / Modules | Responsibility |
|---|---|---|
| **Editor Authoring & Asset Pipeline** | `Assembly-CSharp-Editor` (`Assets/Editor/`) | Procedural 3D prop construction, URP material generation, Mixamo FBX import automation, Animator controller generation, and scene wiring. |
| **Runtime Orchestration & HUD** | `ScenarioProgressionManager`, `VoiceHUDController`, `FireAlarmPromptUI` | Enforces sequential drills, displays top-left objectives, bottom prompts, bottom movie subtitles, top-right mic indicator, and bridges UDP packets. |
| **Player Locomotion & Tooling** | `WorkerController`, `WorkerFollowCamera`, `WorkerProceduralWalk`, `TorchPickup`, `FireExtinguisherInteraction` | Movement, look rotation, Animator `Speed` feed, viewmodel/hand attachment, raycast surface placement. |
| **Hazard Simulation & Procedural Geometry** | `FireEmergencySystem`, `EmergencyButtonPress`, `FireProximityTrigger`, `GasLeakScenario`, `ElectricMCBBox`, `HoseRig`, `TubeMeshFactory` | Particle emissions, lighting flicker/flashes, procedural 3D audio clips, and Catmull-Rom tube mesh generation. |
| **External Voice AI Process** | `voice-safety-trainer/voice_unity_bridge.py` (plus `assistant.py`, `training.py`, `live.py`) | Offline STT, VAD, keyword/LLM safety reasoning, and neural TTS playback. |

---

## 4. Source-Code References

- `Assets/Scripts/*.cs`
- `Assets/Editor/WeldingTraining/*.cs`
- `voice-safety-trainer/voice_unity_bridge.py`

---

## 5. Related Documents

- [Architecture Components](./architecture-components.md)
- [Module Architecture](./module-architecture.md)
- [Component Relationships](./component-relationships.md)
