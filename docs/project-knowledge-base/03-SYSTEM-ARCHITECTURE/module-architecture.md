# Module Architecture

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document logical module boundaries, C# namespaces, assembly definitions, and Python module organization.

---

## 1. Assembly & Namespace Structure

| Compilation Unit / Module | Files / Scope | Namespaces Used |
|---|---|---|
| `Assembly-CSharp` (Runtime) | `Assets/Scripts/*.cs` (15 files), `Assets/TutorialInfo/Readme.cs` | `WeldingTraining` (10 files) and Global namespace (5 files: `WorkerController`, `WorkerFollowCamera`, `WorkerProceduralWalk`, `HoseRig`, `TubeMeshFactory`) |
| `Assembly-CSharp-Editor` (Editor) | `Assets/Editor/FireAlarmPromptSetup.cs`, `Assets/Editor/WeldingTraining/*.cs` (13 files), `Assets/TutorialInfo/Editor/ReadmeEditor.cs` | `WeldingTraining.EditorTools` (13 files) and Global namespace (`FireAlarmPromptSetup`) |
| `WeldingTraining.PlayModeTests` | Referenced by `WeldingTraining.PlayModeTests.csproj` | *Missing `Assets/Tests/PlayMode/` directory on disk* |
| `voice-safety-trainer` (Python) | 5 standalone `.py` scripts (no package `__init__.py`) | Flat script modules executing inside `voice-safety-trainer/venv/` |
| `Assets/Audio` (Asset Gen) | `Assets/Audio/make_alarm.py` | Standalone stdlib Python generator script |

---

## 2. Logical Module Dependency Graph

```mermaid
flowchart TD
    subgraph RuntimeCore["Global Runtime Utilities"]
        TMF["TubeMeshFactory"]
        HR["HoseRig"]
        WC["WorkerController"]
        WFC["WorkerFollowCamera"]
        WPW["WorkerProceduralWalk"]
        HR --> TMF
        WFC --> WC
        WPW --> WC
    end

    subgraph TrainingNamespace["namespace WeldingTraining"]
        SPM["ScenarioProgressionManager"]
        VHC["VoiceHUDController"]
        FAP["FireAlarmPromptUI"]
        FES["FireEmergencySystem"]
        EBP["EmergencyButtonPress"]
        FPT["FireProximityTrigger"]
        FEI["FireExtinguisherInteraction"]
        GLS["GasLeakScenario"]
        MCB["ElectricMCBBox"]
        TP["TorchPickup"]

        SPM --> FES
        SPM --> GLS
        SPM --> MCB
        SPM --> VHC
        SPM --> FEI

        EBP --> FES
        EBP --> FAP
        FPT --> FES
        FPT --> WC
        FEI --> FES
        FEI --> TP
        FEI --> FAP
        FEI --> VHC
        FEI --> SPM
        GLS --> HR
        GLS --> TP
        GLS --> FAP
        GLS --> VHC
        GLS --> SPM
        MCB --> FAP
        MCB --> VHC
        MCB --> SPM
        TP --> FES
        TP --> FAP
        TP --> SPM
    end
```

---

## 3. Notable Namespace Observations

1. `HoseRig`, `TubeMeshFactory`, `WorkerController`, `WorkerFollowCamera`, and `WorkerProceduralWalk` live in the **global namespace**, whereas newer scenario and HUD scripts (`ScenarioProgressionManager`, `GasLeakScenario`, `ElectricMCBBox`, `VoiceHUDController`, etc.) live in **`WeldingTraining`**.
2. Because `Assets/Scripts/` contains no `.asmdef`, all runtime scripts compile into Unity's default `Assembly-CSharp` assembly, allowing `WeldingTraining` scripts to reference global-namespace classes (`HoseRig`, `WorkerController`) directly without `using` directives.
3. `Assets/Editor/` compiles into `Assembly-CSharp-Editor`, which automatically references `Assembly-CSharp`.

---

## 4. Source-Code References

- `Assembly-CSharp.csproj`, `Assembly-CSharp-Editor.csproj`, `WeldingTraining.PlayModeTests.csproj`
- `Assets/Scripts/*.cs`
- `Assets/Editor/**/*.cs`

---

## 5. Related Documents

- [Component Relationships](./component-relationships.md)
- [Project Directory Structure](./project-directory-structure.md)
- [Unity Client Architecture](../06-IMPLEMENTATION/unity-client-architecture.md)
