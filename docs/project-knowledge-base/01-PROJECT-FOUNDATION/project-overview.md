# Project Overview

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Provide a complete business-level and technical-level introduction to the `Mynew` project for new developers, evaluators, and AI coding agents.

---

## 1. What the Project Is

`Mynew` is an interactive **3D Industrial Welding Safety Training Simulator** built with **Unity 6 (`6000.6.2f1`)** and the **Universal Render Pipeline (URP `17.6.0`)**, paired with an **offline Python AI Voice Safety Trainer (`voice-safety-trainer/`)**.

Inside a virtual welding workshop (`WeldingTrainingRoom` in `Assets/Scenes/SampleScene.unity`), a trainee navigates in first person as an articulated humanoid worker (`Worker` / `Worker_XBot`), handles a welding torch connected to pressurized gas cylinders (Argon, CO2, Acetylene), and responds to three sequentially orchestrated workplace emergency drills:

1. **Fire Outbreak:** Extinguishing an active fire at the gas bank/workbench using a wall-mounted fire extinguisher via the PASS method, or silencing the alarm via the wall emergency button.
2. **Gas Leakage:** Isolating a detached, high-pressure Acetylene fuel gas hose by shutting off the cylinder rack valves.
3. **Electrical Hazard:** Isolating a 415V 3-phase short-circuiting Miniature Circuit Breaker (MCB) distribution panel by tripping the main breaker.

Alongside the 3D simulation, the `voice-safety-trainer` Python subsystem communicates with Unity over local **UDP sockets** (`127.0.0.1:5005` and `127.0.0.1:5006`) to provide **real-time offline speech-to-text** (`faster-whisper`), **keyword-based safety guidance**, **neural text-to-speech** (`piper-tts`), and **movie-style HUD subtitles** (`VoiceHUDController.cs`).

---

## 2. Why It Was Developed & Problem Solved

Industrial welding bays combine multiple high-consequence hazards in a confined space: open sparks/hot work, compressed flammable and inert gases (Acetylene, Argon, CO2), and high-voltage 3-phase distribution equipment. Training new workers in live workshops carries physical safety risks, equipment consumables cost, and difficulty staging repeatable multi-hazard emergencies.

`Mynew` solves this by providing:
- A **zero-risk, repeatable virtual workshop** where trainees practice emergency recognition and physical response sequences.
- **Hands-free, offline AI voice coaching and Q&A** so trainees can ask safety questions aloud (e.g., *"where is the exit?"*, *"how do I use the extinguisher?"*) and receive spoken instructions and HUD captions without external cloud APIs or internet connectivity.
- **Code-driven, idempotent scene construction** (`Assets/Editor/WeldingTraining/`) so the entire workshop hardware, materials, animations, and scenario managers can be rebuilt deterministically inside Unity.

---

## 3. High-Level System Architecture

```mermaid
flowchart LR
    User["Trainee (Keyboard, Mouse, Gamepad, Microphone)"]
    subgraph Unity["Unity 6 Client (Assets/Scripts/)"]
        Ctrl["WorkerController + TorchPickup"]
        Prog["ScenarioProgressionManager"]
        Drills["FireEmergencySystem / GasLeakScenario / ElectricMCBBox"]
        HUD["VoiceHUDController + FireAlarmPromptUI"]
    end
    subgraph Python["voice-safety-trainer (Python)"]
        STT["faster-whisper (tiny.en, int8) + VAD"]
        Rules["EMERGENCY_RULES Keyword Matcher"]
        TTS["piper-tts (en_US-lessac-medium)"]
    end

    User --> Ctrl
    User -->|"Mic Audio (16 kHz)"| STT
    Prog --> Drills
    Prog --> HUD
    Drills --> HUD
    HUD <-->|"UDP JSON (5005 / 5006)"| Rules
    STT --> Rules
    Rules --> TTS
    TTS -->|"Headset / Speakers"| User
```

---

## 4. Core Capabilities Summary

| Capability | Primary Implementation | Status |
|---|---|---|
| Sequential 3-Drill Progression & Top-Left Objective HUD | `Assets/Scripts/ScenarioProgressionManager.cs` | `VERIFIED` |
| Fire Emergency Effects, Flashing Beacon & Alarm | `Assets/Scripts/FireEmergencySystem.cs`, `Assets/Audio/emergency_alarm.wav` | `VERIFIED` |
| Fire Extinguisher Pickup, Spray Physics & Suppression | `Assets/Scripts/FireExtinguisherInteraction.cs` | `VERIFIED` |
| Emergency Wall Button Toggle & Editor Click | `Assets/Scripts/EmergencyButtonPress.cs` | `VERIFIED` |
| Gas Hose Detachment & Cylinder Valve Isolation | `Assets/Scripts/GasLeakScenario.cs`, `Assets/Scripts/HoseRig.cs` | `VERIFIED` |
| 415V MCB Electrical Arc Sparks, Hum & Breaker Trip | `Assets/Scripts/ElectricMCBBox.cs` | `VERIFIED` |
| First-Person Locomotion, Mixamo Rig & Welding Torch | `Assets/Scripts/WorkerController.cs`, `Assets/Scripts/TorchPickup.cs` | `VERIFIED` |
| Bidirectional UDP Voice Bridge & Movie Subtitles | `Assets/Scripts/VoiceHUDController.cs`, `voice-safety-trainer/voice_unity_bridge.py` | `VERIFIED` |
| Standalone Ollama LLM Safety Coaching Variants | `voice-safety-trainer/assistant.py`, `training.py`, `live.py` | `VERIFIED` (standalone) |
| Proximity-Dwell Fire Ignition Trigger | `Assets/Scripts/FireProximityTrigger.cs` | `PARTIALLY VERIFIED` (unattached in scene) |
| PlayMode Automated Tests | `WeldingTraining.PlayModeTests.csproj` (references missing `Assets/Tests/PlayMode/`) | `IN PROGRESS` / Missing Source |

---

## 5. Source-Code References

- `Assets/Scripts/ScenarioProgressionManager.cs` — Central drill state machine (`DrillState`) and top-left objective checklist.
- `Assets/Scripts/VoiceHUDController.cs` — UDP listener/sender and movie-caption overlay.
- `Assets/Editor/WeldingTraining/WeldingTrainingAutoBuild.cs` — Automated Editor build orchestration.
- `voice-safety-trainer/voice_unity_bridge.py` — Active Python STT/TTS bridge.
- `ProjectSettings/ProjectSettings.asset` — `productName: Mynew`, `bundleVersion: 0.1.0`.
- `ProjectSettings/ProjectVersion.txt` — Unity `6000.6.2f1`.

---

## 6. Related Documents

- [Project Vision and Mission](./project-vision-and-mission.md)
- [Problem Statement](./problem-statement.md)
- [Project Features Inventory](./project-features-inventory.md)
- [System Architecture](../03-SYSTEM-ARCHITECTURE/system-architecture.md)
- [Complete Project Working](../04-WORKING-AND-WORKFLOWS/complete-project-working.md)
