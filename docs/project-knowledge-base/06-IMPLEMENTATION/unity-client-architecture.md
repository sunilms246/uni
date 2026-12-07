# Unity Client Architecture

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document the Unity 6 URP runtime implementation, MonoBehaviour lifecycle usage, rendering settings, and scene-object wiring.

---

## 1. Engine & Rendering Configuration

- **Unity Version:** `6000.6.2f1` (`ProjectSettings/ProjectVersion.txt`)
- **Render Pipeline:** Universal Render Pipeline (`17.6.0`), configured via `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset`.
- **Quality & Pipeline Assets:** `Assets/Settings/Mobile_RPAsset.asset` and `PC_RPAsset.asset` (`QualitySettings.asset` active quality index `1`).
- **Color Space:** Linear (`m_ActiveColorSpace: 1` in `ProjectSettings/ProjectSettings.asset`).
- **Default Resolution:** `1024x768` windowed/standalone (`ProjectSettings.asset`).
- **Physics:** Gravity `(0, -9.81, 0)`, `m_QueriesHitTriggers: 1` (`DynamicsManager.asset`). Note that `WorkerController` applies its own custom gravity `-18f` (`WorkerController.cs` L12) for responsive first-person jump feel.

---

## 2. Runtime Script Inventory (`Assets/Scripts/`)

| Script | Lines | Namespace | Key Unity Callbacks Used |
|---|---|---|---|
| `ScenarioProgressionManager.cs` | 446 | `WeldingTraining` | `[RuntimeInitializeOnLoadMethod]`, `Awake`, `Start`, `Update` |
| `VoiceHUDController.cs` | 411 | `WeldingTraining` | `Awake`, `Start`, `Update`, `OnDestroy` |
| `FireAlarmPromptUI.cs` | 41 | `WeldingTraining` | `Awake` |
| `FireEmergencySystem.cs` | 437 | `WeldingTraining` | `Awake`, `OnEnable`, `Start`, `Update` |
| `FireExtinguisherInteraction.cs` | 753 | `WeldingTraining` | `Awake`, `Start`, `Update`, `OnDisable` |
| `EmergencyButtonPress.cs` | 287 | `WeldingTraining` | `Awake`, `Update` |
| `FireProximityTrigger.cs` | 193 | `WeldingTraining` | `Awake`, `OnEnable`, `Update`, `OnDrawGizmosSelected` |
| `GasLeakScenario.cs` | 586 | `WeldingTraining` | `[RuntimeInitializeOnLoadMethod]`, `Awake`, `Start`, `Update`, `OnDisable` |
| `ElectricMCBBox.cs` | 739 | `WeldingTraining` | `Awake`, `Start`, `Update`, `OnDisable` |
| `TorchPickup.cs` | 476 | `WeldingTraining` | `Awake`, `Start`, `Update` |
| `WorkerController.cs` | 245 | *(Global)* | `Awake`, `OnEnable`, `OnDisable`, `Update`, `OnValidate` |
| `WorkerFollowCamera.cs` | 110 | *(Global)* | `Awake`, `Start`, `LateUpdate` |
| `WorkerProceduralWalk.cs` | 271 | *(Global)* | `Awake`, `LateUpdate`, `OnValidate` |
| `HoseRig.cs` | 177 | *(Global)* | `Awake`, `OnEnable`, `LateUpdate`, `OnValidate` |
| `TubeMeshFactory.cs` | 127 | *(Global)* | Static class (no MonoBehaviour) |

---

## 3. Lifecycle Coordination Patterns

- **Singleton + Lazy Scene Lookup:** Controllers such as `ScenarioProgressionManager`, `VoiceHUDController`, `FireEmergencySystem`, `GasLeakScenario`, and `ElectricMCBBox` populate `Instance` in `Awake()`, and callers use `ClassName.Instance ?? FindAnyObjectByType<ClassName>()` for order-independent resolution.
- **`LateUpdate()` Ordering:** `HoseRig` and `WorkerFollowCamera` (when enabled) run in `LateUpdate()` so they sample bone/worker transforms *after* `WorkerController.Update()` and `Animator` evaluation.

---

## 4. Related Documents

- [Unity UI and HUD System](./unity-ui-and-hud-system.md)
- [Player Controller, Camera and Animation](./player-controller-camera-and-animation.md)
- [System Architecture](../03-SYSTEM-ARCHITECTURE/system-architecture.md)
