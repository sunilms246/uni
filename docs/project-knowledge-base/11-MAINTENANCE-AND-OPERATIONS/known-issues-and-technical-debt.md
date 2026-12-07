# Known Issues and Technical Debt

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document every verified bug, mismatch, dead code path, and technical debt item discovered in the codebase (recorded only — NOT fixed, per documentation-only mandate).

---

## 1. Verified Bugs & Mismatches

| ID | Issue | Exact Location | Observed Impact |
|---|---|---|---|
| **BUG-01** | **Wrong Rest Pose in Procedural Walk Right Leg** | `Assets/Scripts/WorkerProceduralWalk.cs` (L223) | `ApplyLeg` assigns `_restLeftUpper * Quaternion.Euler(...)` for both left and right upper legs instead of selecting `_restRightUpper` when `upper == _rightUpperLeg`. *(Currently masked because `PlayerAnimator.controller` has clips assigned, disabling `WorkerProceduralWalk`.)* |
| **BUG-02** | **MCB Main Isolator Transform Path Mismatch** | `Assets/Scripts/ElectricMCBBox.cs` (L551) vs. `Assets/Editor/WeldingTraining/ElectricMCBBoxBuilder.cs` (L256) | `ElectricMCBBox.EnsureReferences()` searches `"Interior/Main_Isolator/ToggleHandle"`, while `ElectricMCBBoxBuilder` creates `"Interior/Main_Isolator_3Phase/ToggleHandle"`. Thus `_mainIsoHandle` resolves to `null` at runtime and only `MCB_Switch_5/Toggle` animates on trip. |
| **BUG-03** | **Missing PlayMode Test Source Referenced by `.csproj`** | `WeldingTraining.PlayModeTests.csproj` (L55, L58) | References `Assets\Tests\PlayMode\FireProximityTriggerTests.cs` and `.asmdef`, neither of which exists on disk. |
| **BUG-04** | **Emergency Button Resets Fire Without Completing Scenario 1** | `Assets/Scripts/EmergencyButtonPress.cs` (L63–69) vs. `ScenarioProgressionManager.cs` | Pressing `F` at `EmergencyButton` calls `FireEmergencySystem.ResetEmergency()`, stopping the fire while leaving `fireOutbreakState == DrillState.InProgress` indefinitely (until `R` reset), because only `FireExtinguisherInteraction.CompleteExtinguish()` calls `OnFireOutbreakCompleted()`. |
| **BUG-05** | **Voice Rule 7 Direction Mismatch vs. Scene Geometry** | `voice-safety-trainer/voice_unity_bridge.py` (L63) vs. `SampleScene.unity` | Spoken guidance tells the user `"Follow the green emergency exit signs to the West door"`, whereas `FireExitDoor_Panel` is on the North wall (`Z = 3.96`) and `FireExtinguisher` / `EmergencyButton` are on `Wall_West`. |
| **BUG-06** | **Integration Guide References Non-Existent Clickable HUD Buttons** | `voice-safety-trainer/VOICE_INTEGRATION_GUIDE.md` (L31–32) | Docs mention `[Mute Button]` and `[Clear Button]` on the HUD; current `VoiceHUDController.cs` is pure-text movie captions controlled solely via hotkey `V` (`CleanOldUI()` removes old card/button UI). |
| **BUG-07** | **Legacy `Arial.ttf` Font Reference in Prompt Setup** | `Assets/Editor/FireAlarmPromptSetup.cs` (L42) | Requests `Resources.GetBuiltinResource<Font>("Arial.ttf")`, whereas `FireExtinguisherBuilder.cs` (L382) notes Unity 6 renamed the built-in font to `"LegacyRuntime.ttf"`. |

---

## 2. Dead Code, Unused Fields & Technical Debt

1. **Unused `EmergencyButtonPress` XR/Raycast Methods:** `IsAimedAt()`, `ClearLineToButton()`, `InteractPressedThisFrame()`, `PressedAny()`, `_hovered` in `EmergencyButtonPress.cs` are unused in `Update()` (which uses `InPressRange` + `Keyboard.current.fKey`).
2. **Unused `GasLeakScenario` Timer Fields:** `minWorkDuration`, `maxWorkDuration`, `_workTimer`, `_leakTriggerDelay`, `_torchPickup` in `GasLeakScenario.cs` are unused after scenario control moved to `ScenarioProgressionManager`.
3. **Unattached `FireProximityTrigger.cs`:** Complete component in `Assets/Scripts/` not present on any GameObject in `SampleScene.unity`.
4. **Unused `ScenarioProgressionManager._initialized`:** Declared at `ScenarioProgressionManager.cs` L46, never read or written.
5. **Dual-Script `Space` Key Binding:** Pressing `Space` while holding `FireExtinguisher` triggers both `WorkerController` jump and extinguisher spray.
6. **Concurrent `out.wav` Race Condition:** `voice_unity_bridge.py` spawns un-synchronized threads writing to `"out.wav"` when `speak` commands arrive rapidly.
7. **Unpinned Python Dependencies:** `voice-safety-trainer/requirements.txt` specifies no package versions.
8. **`Thread.Abort()` Usage:** `VoiceHUDController.OnDestroy()` calls `_receiveThread?.Abort()` (unsupported/no-op on modern .NET, though `_udpClient?.Close()` unblocks `Receive()` cleanly).

---

## 3. Related Documents

- [Troubleshooting](./troubleshooting.md)
- [Future Enhancements and Roadmap](./future-enhancements-and-roadmap.md)
- [Model Evaluation and Limitations](../07-ALGORITHMS-AND-AI/model-evaluation-and-limitations.md)
