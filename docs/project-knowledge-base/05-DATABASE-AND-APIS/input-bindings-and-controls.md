# Input Bindings and Controls

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document every keyboard, mouse, gamepad, and XR input binding actually polled by runtime scripts alongside `InputSystem_Actions.inputactions`.

---

## 1. Active Runtime Input Bindings (Code-Verified)

Note: Although `Assets/InputSystem_Actions.inputactions` defines `Player` and `UI` action maps, the runtime scripts poll `UnityEngine.InputSystem.Keyboard.current`, `Mouse.current`, and `Gamepad.current` directly rather than binding to `InputActionReference` assets (`activeInputHandler: 1` in `ProjectSettings.asset`).

| Key / Input | Context / Condition | Action Performed | Source Reference |
|---|---|---|---|
| `W` / `A` / `S` / `D` | `WorkerController.InputEnabled == true` | Horizontal movement relative to worker facing (`2.4 m/s` walk). | `WorkerController.cs` (L187–194) |
| `Left Shift` | Held with movement | Sprint (`4.6 m/s`). | `WorkerController.cs` (L193, L206) |
| `Space` | Grounded (`_controller.isGrounded`) | Jump (`jumpHeight = 1.1 m`, `gravity = -18`). | `WorkerController.cs` (L218–221) |
| `Mouse Delta` | `WorkerController.InputEnabled == true` | Camera/head yaw & pitch (`sensitivity = 2.2`, pitch `[-75°, +75°]`). | `WorkerController.cs` (L138–145) |
| `Gamepad Left Stick` / `Click` / `Right Stick` / `South` | Gamepad connected | Move / Sprint / Look (`140°/s`) / Jump. | `WorkerController.cs` (L139, L196–201, L219) |
| `F` | Within `2.0 m` (`SampleScene`) of `Torch` & `!fireAlarmPriority` | Pick up or put down welding torch. | `TorchPickup.cs` (L132–139) |
| `F` | Within `3.0 m` of `EmergencyButton` & `FireEmergencySystem.IsActive` | Silence active fire alarm (`EmergencyButtonPress.Press()`). | `EmergencyButtonPress.cs` (L100–112) |
| `Left Click` (Editor Only) | `#if UNITY_EDITOR` in `EmergencyButtonPress` | SphereCast click on `EmergencyButton` from any distance. | `EmergencyButtonPress.cs` (L270–284) |
| `E` | Within `2.5 m` of `FireExtinguisher` (or while holding) | Pick up extinguisher (auto-drops torch) or put it down. | `FireExtinguisherInteraction.cs` (L241–247, L307–314) |
| `Left Click` or `Space` | While holding `FireExtinguisher` | Spray CO2/foam particles & hiss; suppress fire when aimed. | `FireExtinguisherInteraction.cs` (L317–325) |
| `E` | Scenario 2 active & within `2.4 m` of `GasBottleRack` | Shut off Acetylene cylinder handwheel valve & isolate leak. | `GasLeakScenario.cs` (L375–379) |
| `G` | Anytime in Play mode | Toggle/test `GasLeakScenario` (Trigger if dormant, Reset if active/closed). | `GasLeakScenario.cs` (L335–346) |
| `E` | Within `2.2 m` & `<= 75°` look angle to `ElectricMCBBox` | Trip or reset main MCB breaker. | `ElectricMCBBox.cs` (L198–202) |
| `V` | Anytime in Play mode | Toggle Voice AI microphone mute (`VoiceHUDController.ToggleMute()`). | `VoiceHUDController.cs` (L80–84) |
| `R` | Anytime in Play mode | Reset all 3 scenarios and restart Scenario 1 (`ResetAllScenarios()`). | `ScenarioProgressionManager.cs` (L89–94) |

---

## 2. `InputSystem_Actions.inputactions` vs. Actual Scripts

- `Assets/InputSystem_Actions.inputactions` is the standard Unity Input System template asset (`Move`, `Look`, `Attack`, `Interact`, `Crouch`, `Jump`, `Previous`, `Next`, `Sprint` under `Player` map, referenced by `EditorBuildSettings.asset`).
- None of the custom `Assets/Scripts/*.cs` files use `PlayerInput` or generated C# wrapper classes from `InputSystem_Actions.inputactions`; instead they query `Keyboard.current`, `Mouse.current`, and `Gamepad.current` directly.
- Note on `EmergencyButtonPress.cs`: Defines `InteractPressedThisFrame()` with `XRController.leftHand` / `rightHand` polling (`gripPressed`, `triggerPressed`, `primaryButton`), but `Update()` calls `kb.fKey.wasPressedThisFrame` directly instead of `InteractPressedThisFrame()`.

---

## 3. Related Documents

- [User Journeys and Interaction Flow](../02-REQUIREMENTS-AND-USERS/user-journeys-and-interaction-flow.md)
- [Player Controller, Camera and Animation](../06-IMPLEMENTATION/player-controller-camera-and-animation.md)
- [Known Issues and Technical Debt](../11-MAINTENANCE-AND-OPERATIONS/known-issues-and-technical-debt.md)
