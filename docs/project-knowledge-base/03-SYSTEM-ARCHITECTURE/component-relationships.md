# Component Relationships

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Map exact runtime call chains, singleton accesses, serialized object references, and `GameObject.Find` lookups across the codebase.

---

## 1. Runtime Interaction & Call Map

```mermaid
flowchart LR
    SPM["ScenarioProgressionManager"] -->|"TriggerEmergency()"| FES["FireEmergencySystem"]
    SPM -->|"TriggerGasLeak()"| GLS["GasLeakScenario"]
    SPM -->|"ActivateHazard()"| MCB["ElectricMCBBox"]
    SPM -->|"ResetEmergency() / ResetScenario() / ResetDormant()"| FES & GLS & MCB
    SPM -->|"PutDown()"| FEI["FireExtinguisherInteraction"]
    SPM -->|"ShowSystemSubtitle() + SendToPython(speak)"| VHC["VoiceHUDController"]

    FEI -->|"OnFireOutbreakCompleted()"| SPM
    FEI -->|"ResetEmergency()"| FES
    FEI -->|"DropTorch()"| TP["TorchPickup"]
    FEI -->|"ShowPrompt() / HidePrompt()"| FAP["FireAlarmPromptUI"]
    FEI -->|"ShowSystemSubtitle() + SendToPython(speak)"| VHC

    EBP["EmergencyButtonPress"] -->|"ResetEmergency()"| FES
    EBP -->|"HidePrompt() / ShowPrompt()"| FAP

    GLS -->|"end = DetachedHoseNozzle / Rebuild()"| HR["HoseRig"]
    GLS -->|"OnGasLeakCompleted()"| SPM
    GLS -->|"ShowPrompt() / HidePrompt()"| FAP
    GLS -->|"ShowSystemSubtitle() + SendToPython(speak)"| VHC

    MCB -->|"OnElectricalHazardCompleted()"| SPM
    MCB -->|"ShowPrompt() / HidePrompt()"| FAP
    MCB -->|"ShowSystemSubtitle() + SendToPython(speak)"| VHC

    TP -->|"TriggerEmergency() (if SPM == null)"| FES
    TP -->|"ShowPrompt() / HidePrompt()"| FAP
    TP -.->|"Yields F key if fireSystem.IsActive"| EBP

    VHC <-->|"UDP 5005 / 5006 JSON"| PY["voice_unity_bridge.py"]
```

---

## 2. Coupling Mechanisms Used in Unity Scripts

The scripts connect through three distinct binding patterns:

### 2.1 Serialized Inspector References (Wired by Editor Builders)
- `FireEmergencySystem` holds serialized references to `fireEffect`, `smokeEffect`, `fireLight`, `emergencyRedLight`, `emergencyRedLens`, `emergencyButton`, `buttonCap`, and `emergencyAlarm` (wired by `FireEmergencyBuilder.Wire`).
- `ElectricMCBBox` holds serialized references to `sparkLight`, `sparkParticles`, `smokeParticles`, `faultLed`, `sparkAudio`, `ambientHumAudio` (wired by `ElectricMCBBoxBuilder`).
- `FireAlarmPromptUI` holds serialized `promptText` (wired by `FireAlarmPromptSetup`).
- `WorkerController` holds serialized `headPivot` (wired to `Worker/HeadPivot` by `FirstPersonCameraSetup`).
- `HoseRig` holds `start` (`Hose_Outlet`) and `end` (`Torch_Hose_Inlet`) wired by `GasCylinderBuilder`.

### 2.2 Static `Instance` Singletons
Five classes expose `public static <Class> Instance { get; private set; }`:
- `ScenarioProgressionManager.Instance`
- `VoiceHUDController.Instance`
- `FireAlarmPromptUI.Instance`
- `FireEmergencySystem.Instance`
- `GasLeakScenario.Instance`
- `ElectricMCBBox.Instance`

### 2.3 Dynamic Scene Name Lookups (`GameObject.Find` & `transform.Find`)
Many runtime scripts look up scene nodes dynamically by exact string name:
- `"Worker"`, `"HeadPivot"`, `"Floor"`, `"WeldingTrainingRoom"`
- `"FireEmergency"`, `"FireAnchor"`, `"FireEffect"`, `"SmokeEffect"`, `"EmergencyRedLight"`, `"EmergencyButton"`
- `"GasBottleRack"`, `"GasBottle_Acetylene"`, `"GasBottle_Acetylene_Hose"`, `"Handwheel"`, `"Torch"`, `"Torch_Hose_Inlet"`
- `"WeldBench_Top"`, `"WeldingMachine"`
- `"Interior/Main_Isolator/ToggleHandle"` and `"Interior/MCB_Switch_5/Toggle"` *(Note: `ElectricMCBBoxBuilder` actually names the main isolator `"Main_Isolator_3Phase"` — see [Known Issues and Technical Debt](../11-MAINTENANCE-AND-OPERATIONS/known-issues-and-technical-debt.md)!)*
- `"MovieSubtitleCanvas"`, `"FireAlarmPromptCanvas"`

---

## 3. Source-Code References

- `Assets/Scripts/ScenarioProgressionManager.cs`
- `Assets/Scripts/ElectricMCBBox.cs` (L551–556 vs. `ElectricMCBBoxBuilder.cs` L256)
- `Assets/Scripts/FireExtinguisherInteraction.cs` (L117–173, L455–495)
- `Assets/Scripts/GasLeakScenario.cs` (L100–151)

---

## 4. Related Documents

- [Module Architecture](./module-architecture.md)
- [Application Initialization](../04-WORKING-AND-WORKFLOWS/application-initialization.md)
- [Known Issues and Technical Debt](../11-MAINTENANCE-AND-OPERATIONS/known-issues-and-technical-debt.md)
