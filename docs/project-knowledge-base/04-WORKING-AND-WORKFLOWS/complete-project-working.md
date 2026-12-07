# Complete Project Working

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Provide a unified end-to-end technical explanation of how every subsystem in `Mynew` initializes, executes, communicates, and terminates during a full training run.

---

## 1. Two-Process Execution Model

`Mynew` operates as two cooperative processes running on the same Windows host:

1. **Unity Simulation Process (`SampleScene.unity`):** Runs the real-time 60+ FPS game loop (`Awake` → `OnEnable` → `Start` → `Update` → `LateUpdate` → `OnDisable`/`OnDestroy`), rendering the URP welding workshop, moving `Worker`, updating `HoseRig` meshes, managing particle/light/audio hazards, polling `Keyboard`/`Mouse`/`Gamepad`, and displaying uGUI HUD elements.
2. **Python Voice Safety Bridge (`voice-safety-trainer/voice_unity_bridge.py`):** Runs three concurrent execution streams:
   - **Main Thread:** Reads `16 kHz` mono PCM chunks (`2.5 s` / `40,000` samples) from `sounddevice.InputStream` queue `q`, evaluates RMS gate, runs `faster-whisper`, filters hallucinations, matches `EMERGENCY_RULES`, and spawns TTS threads.
   - **UDP Listener Daemon Thread (`listen_unity_commands`):** Blocks on `sock.recvfrom(4096)` on UDP `0.0.0.0:5005` for `ping`, `toggle_mute`, and `speak` JSON commands from Unity.
   - **On-Demand TTS Threads (`speak_audio`):** Invokes `python -m piper` to synthesize `out.wav`, plays it via `sounddevice.play`, drains `q` so the AI never transcribes its own speaker output, and notifies Unity of `speaking` → `listening` status transitions.

---

## 2. Master Runtime Lifecycle

```mermaid
sequenceDiagram
    participant Py as voice_unity_bridge.py
    participant Unity as Unity (SampleScene)
    participant SPM as ScenarioProgressionManager
    participant VHC as VoiceHUDController

    Py->>Py: Load WhisperModel("tiny.en", cpu, int8)
    Py->>Py: Start listen_unity_commands() on UDP :5005
    Py-->>Unity: UDP :5006 {"type":"status","state":"listening"}
    Py->>Py: speak_audio("Emergency Voice System online...")

    Unity->>VHC: Awake() -> CleanOldUI() -> EnsureMovieSubtitleHUD()
    Unity->>SPM: RuntimeInitializeOnLoadMethod -> Awake()
    VHC->>VHC: Start() -> bind UDP :5006 thread -> send {"type":"ping"} to :5005
    Py-->>VHC: UDP :5006 {"type":"status","state":"listening/muted"}

    SPM->>SPM: Start() -> EnsureObjectiveHUD() -> Wait 2.0s
    SPM->>Unity: StartScenario1_FireOutbreak() -> FireEmergencySystem.TriggerEmergency()
    SPM->>VHC: ShowSystemSubtitle() + SendToPython("speak")
    VHC-->>Py: UDP :5005 {"type":"speak","text":"Safety Training Drill started!..."}
    Py->>Py: Piper TTS -> out.wav -> sd.play()

    Note over Unity,Py: Trainee completes Fire -> (4s) -> Gas Leak -> (4s) -> Electrical MCB -> All Complete!
```

---

## 3. Drill State Machine

`ScenarioProgressionManager` maintains three independent `DrillState` fields (`Pending`, `InProgress`, `Completed`), advancing strictly in sequence:

```mermaid
stateDiagram-v2
    [*] --> InitialDelay: Scene Loaded (2.0s)
    InitialDelay --> Scenario1_Fire: StartScenario1_FireOutbreak()
    Scenario1_Fire --> Wait2: FireExtinguisherInteraction.CompleteExtinguish()
    Wait2 --> Scenario2_Gas: 4.0s delay (StartScenario2_GasLeakage)
    Scenario2_Gas --> Wait3: GasLeakScenario.ShutOffGasValves()
    Wait3 --> Scenario3_Electric: 4.0s delay (StartScenario3_ElectricalHazard)
    Scenario3_Electric --> AllComplete: ElectricMCBBox.ToggleIsolation() (isIsolated=true)
    AllComplete --> InitialDelay: Press 'R' (ResetAllScenarios)
    Scenario1_Fire --> InitialDelay: Press 'R'
    Scenario2_Gas --> InitialDelay: Press 'R'
    Scenario3_Electric --> InitialDelay: Press 'R'
```

---

## 4. Source-Code References

- `Assets/Scripts/ScenarioProgressionManager.cs`
- `Assets/Scripts/VoiceHUDController.cs`
- `voice-safety-trainer/voice_unity_bridge.py`

---

## 5. Related Documents

- [Application Initialization](./application-initialization.md)
- [End-to-End Workflow](./end-to-end-workflow.md)
- [Data Flow](./data-flow.md)
