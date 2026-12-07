# State and Storage Architecture

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document how `Mynew` manages runtime state, scene persistence, static asset storage, and temporary audio artifacts, clarifying the absence of any SQL/NoSQL database.

---

## 1. Database Status

- **Relational / NoSQL Database:** `NOT APPLICABLE` — `Mynew` does **not** use SQLite, PostgreSQL, MySQL, MongoDB, Firebase, or Unity `PlayerPrefs`.
- **Persistence Model:** Static scene & asset configuration serialized as **Unity YAML** (`SampleScene.unity`, `*.asset`, `*.mat`, `*.controller`), plus an **in-memory runtime state model** and a single transient TTS audio file (`voice-safety-trainer/out.wav`).

---

## 2. State & Storage Layers

```mermaid
flowchart TB
    subgraph DiskStatic["Static Project Storage (Unity YAML + Binary Assets)"]
        Scene["Assets/Scenes/SampleScene.unity\n(Scene Hierarchy & Serialized Component Fields)"]
        Settings["ProjectSettings/*.asset\n(Engine, URP, Input, Physics, Audio Config)"]
        Anim["Assets/Animations/PlayerAnimator.controller\n(State Machine & Clip GUIDs)"]
        Models["Assets/Characters/*.fbx, Assets/Models/*.asset,\nAssets/Meshes/**/*.asset, Assets/Materials/**/*.mat"]
        Voices["voice-safety-trainer/voices/\nen_US-lessac-medium.onnx (.json)"]
    end

    subgraph RuntimeMem["In-Memory Runtime State (Ephemeral)"]
        SPM["ScenarioProgressionManager\n(fireOutbreakState, gasLeakageState, electricalHazardState)"]
        Hazards["FireEmergencySystem.IsActive\nGasLeakScenario._isLeakActive / _isValvesShutOff\nElectricMCBBox._hazardActive / _isIsolated"]
        Tools["TorchPickup._isHolding\nFireExtinguisherInteraction._isHolding / _extinguishProgress"]
        VoiceState["VoiceHUDController._currentVoiceState / _isMuted\nvoice_unity_bridge.py is_muted / is_speaking / q"]
    end

    subgraph DiskTransient["Transient Runtime Output"]
        Wav["voice-safety-trainer/out.wav\n(Overwritten on each Piper TTS call)"]
        BuildLog["Temp/welding_build_log.txt\n(Editor auto-build trace)"]
    end

    DiskStatic -->|"Loaded on Scene Load / Startup"| RuntimeMem
    RuntimeMem -->|"Piper TTS"| Wav
```

---

## 3. Editor vs. Runtime Serialization Rules

- **Editor-Time Serialization:** Scripts in `Assets/Editor/WeldingTraining/` write changes to `SampleScene.unity`, `Assets/Materials/WeldingTraining/*.mat`, `Assets/Meshes/WeldingTraining/*.asset`, and `Assets/Animations/PlayerAnimator.controller` via `SerializedObject`, `Undo`, `EditorUtility.SetDirty`, `AssetDatabase.SaveAssets()`, and `EditorSceneManager.SaveScene()`.
- **Runtime Non-Persistence:** Changes made in Play mode (moving `Worker`, picking up `Torch`, tripping `ElectricMCBBox`, updating `DrillState`) live solely in RAM and revert when Play mode ends.

---

## 4. Source-Code References

- `Assets/Scenes/SampleScene.unity`
- `Assets/Scripts/ScenarioProgressionManager.cs`
- `Assets/Editor/WeldingTraining/WeldingTrainingAutoBuild.cs`
- `voice-safety-trainer/voice_unity_bridge.py`

---

## 5. Related Documents

- [Scene and Asset Schema](./scene-and-asset-schema.md)
- [User Data and Profiles](../02-REQUIREMENTS-AND-USERS/user-data-and-profiles.md)
- [Validation and Safety Rules](./validation-and-safety-rules.md)
