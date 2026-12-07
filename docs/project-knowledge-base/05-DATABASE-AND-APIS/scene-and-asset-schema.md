# Scene and Asset Schema

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document the serialized object hierarchy, entity relationships, and component property overrides in `Assets/Scenes/SampleScene.unity` and `Assets/Animations/PlayerAnimator.controller`.

---

## 1. Scene Entity-Component Relationship Diagram (`SampleScene.unity`)

```mermaid
erDiagram
    SampleScene ||--|| DirectionalLight : root
    SampleScene ||--|| GlobalVolume : root
    SampleScene ||--|| WeldingTrainingRoom : root

    WeldingTrainingRoom ||--|| ScenarioProgressionManager : "MonoBehaviour"
    WeldingTrainingRoom ||--|| GasLeakScenario : "MonoBehaviour"
    WeldingTrainingRoom ||--|| Worker : child
    WeldingTrainingRoom ||--|| FireEmergency_System : child
    WeldingTrainingRoom ||--|| FireEmergency : child
    WeldingTrainingRoom ||--|| FireExtinguisher : child
    WeldingTrainingRoom ||--|| EmergencyButton : child
    WeldingTrainingRoom ||--|| EmergencyRedLight : child
    WeldingTrainingRoom ||--|| ElectricMCBBox : child
    WeldingTrainingRoom ||--|| FireAlarmPromptCanvas : child
    WeldingTrainingRoom ||--|{ GasBottle : "Argon / CO2 / Acetylene"
    WeldingTrainingRoom ||--|| GasCylinders_Hoses : child

    Worker ||--|| WorkerController : "MonoBehaviour"
    Worker ||--|| TorchPickup : "MonoBehaviour"
    Worker ||--|| HeadPivot : child
    HeadPivot ||--|| MainCamera : child
    Worker ||--|| Worker_XBot : "Instantiated Rig"
    Worker_XBot ||--|| WorkerProceduralWalk : "MonoBehaviour"

    GasCylinders_Hoses ||--|{ HoseRig : "3 Hoses"
    FireAlarmPromptCanvas ||--|| FireAlarmPromptUI : "MonoBehaviour"
    FireAlarmPromptCanvas ||--|| VoiceHUDController : "MonoBehaviour"
    FireEmergency_System ||--|| FireEmergencySystem : "MonoBehaviour"
    EmergencyButton ||--|| EmergencyButtonPress : "MonoBehaviour"
    FireExtinguisher ||--|| FireExtinguisherInteraction : "MonoBehaviour"
    ElectricMCBBox ||--|| ElectricMCBBox_Script : "MonoBehaviour"
```

---

## 2. Serialized Scene Hierarchy & Coordinates (`SampleScene.unity`)

| GameObject | Parent | Local Position (`X, Y, Z`) | Attached Key Components |
|---|---|---|---|
| `Directional Light` | Root | `(0, 3, 0)` | `Light` |
| `Global Volume` | Root | `(0, 0, 0)` | URP `Volume` (`SampleSceneProfile.asset`) |
| `WeldingTrainingRoom` | Root | `(0, 0, 0)` | `ScenarioProgressionManager`, `GasLeakScenario` |
| `Worker` | `WeldingTrainingRoom` | `(0.5, 0, -2.14)` | `CharacterController`, `WorkerController`, `TorchPickup` |
| `HeadPivot` | `Worker` | `(0, 1.66, 0)` | Empty look pivot (`Main Camera` child) |
| `Main Camera` | `HeadPivot` | `(0, 0, 0)` | `Camera` (`nearClip=0.02`), `AudioListener`, `WorkerFollowCamera` (`enabled=0`) |
| `FireExtinguisher` | `WeldingTrainingRoom` | `(-5.91, 1.1, -1)` | `CapsuleCollider`, `FireExtinguisherInteraction` |
| `EmergencyButton` | `WeldingTrainingRoom` | `(-5.98, 1.15, -0.55)` | `EmergencyButtonPress`, `AudioSource` (`emergency_alarm.wav`) |
| `EmergencyRedLight` | `WeldingTrainingRoom` | `(-5.945, 1.80, -1)` | `Light` (Red Point), `Housing`, `Lens` |
| `FireAnchor` | `WeldingTrainingRoom` | `(-3.2, 0.4, 2.45)` | Empty marker |
| `FireEmergency` | `WeldingTrainingRoom` | `(-3.2, 0.4, 2.45)` | `FireEffect`, `SmokeEffect`, `FireLight` |
| `FireEmergency_System` | `WeldingTrainingRoom` | `(0, 0, 0)` | `FireEmergencySystem` |
| `GasBottleRack` | `WeldingTrainingRoom` | `(-3.2, 0.1, 3)` | Rack geometry |
| `GasBottle_Argon` / `CO2` / `Acetylene` | `WeldingTrainingRoom` | `(-3.5/-2.9/-2.3, 0.3, 3)` | `CapsuleCollider` + 16 primitive children + `Hose_Outlet` |
| `GasCylinders_Hoses` | `WeldingTrainingRoom` | `(0, 0, 0)` | 3 children each with `HoseRig`, `MeshFilter`, `MeshRenderer` |
| `ElectricMCBBox` | `WeldingTrainingRoom` | `(4.55, 1.68, 3.94)` | `ElectricMCBBox`, `AudioSource`, `MainsHumAudio`, `Cabinet`, `DoorHinge`, `Conduits`, `Interior`, `Indicators`, `FaultSparkPoint` |
| `FireAlarmPromptCanvas` | `WeldingTrainingRoom` | `(0, 0, 0)` | `Canvas`, `CanvasScaler`, `GraphicRaycaster`, `FireAlarmPromptUI`, `VoiceHUDController`, `PromptText` |

---

## 3. Verified Serialized Component Overrides in `SampleScene.unity`

Values saved directly in `SampleScene.unity` that differ from or confirm C# field defaults:

| Component | Field | C# Default | `SampleScene.unity` Value |
|---|---|---|---|
| `FireExtinguisherInteraction` | `pickupRange` | `2.5f` | `2.5` |
| `FireExtinguisherInteraction` | `extinguishDuration` | `1.6f` | **`2.2`** |
| `TorchPickup` | `pickupRange` | `3f` | **`2`** |
| `TorchPickup` | `fireIgnitionDelay` | `3.5f` | **`10`** |
| `WorkerController` | `walkSpeed` / `runSpeed` | `2.4f` / `4.6f` | `2.4` / `4.6` |
| `FireEmergencySystem` | `startActive` | `false` | `0` (`false`) |
| `FireEmergencySystem` | `flashesPerSecond` / `flashDutyCycle` | `1f` / `0.45f` | `1` / `0.45` |
| `VoiceHUDController` | `listenPort` / `sendPort` / `pythonHost` | `5006` / `5005` / `"127.0.0.1"` | `5006` / `5005` / `"127.0.0.1"` |
| `ElectricMCBBox` | `minInterval` / `maxInterval` / `hazardRange` / `interactionRange` | `2.2f` / `5.8f` / `1.1f` / `2.2f` | `2.2` / `5.8` / `1.1` / `2.2` |
| `ScenarioProgressionManager` | `initialDrillDelay` / `delayBetweenDrills` | `2.0f` / `4.0f` | `2` / `4` |
| `GasLeakScenario` | `rackInteractRange` | `2.4f` | `2.4` |
| `EmergencyButtonPress` | `pressRange` | `3f` | `3` |

---

## 4. Source-Code References

- `Assets/Scenes/SampleScene.unity`
- `Assets/Editor/WeldingTraining/FireEmergencyBuilder.cs`
- `Assets/Editor/WeldingTraining/GasCylinderBuilder.cs`
- `Assets/Editor/WeldingTraining/ElectricMCBBoxBuilder.cs`

---

## 5. Related Documents

- [State and Storage Architecture](./state-and-storage-architecture.md)
- [Procedural 3D Geometry and Materials](../06-IMPLEMENTATION/procedural-3d-geometry-and-materials.md)
