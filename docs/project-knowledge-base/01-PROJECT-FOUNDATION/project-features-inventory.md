# Project Features Inventory

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Complete inventory of every feature implemented or partially implemented in `Mynew`, mapped to access controls, source files, inputs, processing, outputs, and status.

---

## 1. Master Feature Matrix

| ID | Feature Name | Purpose | Access / Trigger | Frontend / UI | Backend / Core Logic | Status |
|---|---|---|---|---|---|---|
| **F-01** | Sequential Drill Orchestration & Objective HUD | Enforces 1 active drill at a time (`Fire` → `Gas` → `Electrical`), displays top-left checklist with pulsing active marker and green `✔` ticks. | Automatic on Play (`2s` delay); `R` key resets all drills. | `ScenarioProgressionManager.EnsureObjectiveHUD()` (`TopLeftObjectivesPanel`) | `ScenarioProgressionManager.cs` | `VERIFIED` |
| **F-02** | First-Person Worker Locomotion & Animation | WASD/Gamepad movement, Shift run (`4.6 m/s`), Space jump, mouse/gamepad look with head-before-body yaw (`35°`), Mixamo `Idle`/`Walk`/`Run` animation. | Always active when `InputEnabled == true`. | 1st-person `Main Camera` on `HeadPivot` (`1.66 m`) | `WorkerController.cs`, `PlayerAnimator.controller` | `VERIFIED` |
| **F-03** | Third-Person Follow Camera (Disabled Mode) | Smooth-damped orbit camera with SphereCast wall collision avoidance. | Editor menu `Restore Third-Person Camera` | `Main Camera` | `WorkerFollowCamera.cs`, `FirstPersonCameraSetup.cs` | `VERIFIED` (disabled in scene) |
| **F-04** | Procedural Walk Fallback | Synthesizes leg/arm/hip/spine walking motion if `Animator` lacks clips. | Automatic in `Awake()` if no clips exist. | `Worker_XBot` bones | `WorkerProceduralWalk.cs` | `VERIFIED` (auto-stands down) |
| **F-05** | Welding Torch Pickup & Placement | Pick up torch to right hand (`mixamorig:RightHand`) and drop onto workbench, welding machine, or floor. | `F` key within `2m` (`SampleScene` override) when fire alarm is not active. | `FireAlarmPromptUI` prompt | `TorchPickup.cs` | `VERIFIED` |
| **F-06** | Fire Emergency Simulation | Activates fire & smoke particle systems, flickering orange point light, flashing red wall beacon, pressed emergency button cap, and looping alarm WAV. | Triggered by Scenario 1 (`ScenarioProgressionManager`), Editor menu, or `TorchPickup` fallback if manager absent. | Particle effects, lights, `VoiceHUDController` caption | `FireEmergencySystem.cs`, `FireEmergencyBuilder.cs` | `VERIFIED` |
| **F-07** | Fire Extinguisher Pickup & Suppression | Pick up extinguisher (`E`), attach to viewmodel (`HeadPivot`), spray CO2/foam particles + procedural hiss (`Left Click` / `Space`), shrink fire over `2.2s` (`SampleScene`), complete Scenario 1 at `0.88` progress. | `E` within `2.5m`; `Left Click` or `Space` to spray; `E` to put down. | Viewmodel attachment, `FireAlarmPromptUI`, `VoiceHUDController` | `FireExtinguisherInteraction.cs` | `VERIFIED` |
| **F-08** | Emergency Wall Button Toggle | Silences active fire alarm, extinguishes emergency visuals, and resets button cap. | `F` within `3m` of `EmergencyButton`, or Left Click in Editor. | `FireAlarmPromptUI` (`Press F to stop fire alarm`) | `EmergencyButtonPress.cs` | `VERIFIED` |
| **F-09** | Proximity Dwell Fire Trigger | Ignites fire after worker stays within `2.5m` of `WeldBench_Top` for `5s`. | Continuous `Update()` dwell check. | None directly (fires `UnityEvent`) | `FireProximityTrigger.cs` | `PARTIALLY VERIFIED` (unattached in scene) |
| **F-10** | Gas Leakage Scenario & Valve Isolation | Detaches `GasBottle_Acetylene_Hose` to a floor nozzle (`DetachedHoseNozzle`), sprays dense white pressurized gas jet + 3D hiss, rotates `Handwheel` on `E` shutoff near `GasBottleRack`. | Scenario 2 auto-trigger (`4s` after Scenario 1) or `G` hotkey toggle; `E` within `2.4m` of rack. | `FireAlarmPromptUI`, `VoiceHUDController`, `HoseRig` re-target | `GasLeakScenario.cs`, `HoseRig.cs` | `VERIFIED` |
| **F-11** | Electrical MCB Hazard & Breaker Isolation | Intermittent 3-type arc sparks, flickering blue-white point light, 3D spark audio, 50Hz mains hum, pulsing red fault LED; `E` trips breaker handles down, switches LED green, completes Scenario 3. | Scenario 3 auto-trigger (`4s` after Scenario 2); `E` within `2.2m` looking within `75°`. | `FireAlarmPromptUI`, `VoiceHUDController`, MCB LEDs & handles | `ElectricMCBBox.cs`, `ElectricMCBBoxBuilder.cs` | `VERIFIED` |
| **F-12** | Real-Time Voice HUD & UDP Bridge | Movie-style bottom subtitles (Cyan `You:` / Gold `Safety AI:`), pulsing top-right mic status, `V` mute toggle, bidirectional UDP JSON (`5005`/`5006`). | Automatic on Play + `run_voice_bridge.bat`; `V` key mutes/unmutes. | `VoiceHUDController` (`MovieSubtitleCanvas`) | `VoiceHUDController.cs`, `voice_unity_bridge.py` | `VERIFIED` |
| **F-13** | Offline Speech Recognition & Rule-Based Safety AI | Captures 16 kHz mic chunks (`2.5s`), filters noise/VAD/hallucinations, matches 9 safety keyword categories, speaks replies via Piper TTS (`en_US-lessac-medium`). | Continuous mic loop when bridge is running and unmuted. | Console logs + UDP `player_caption` / `system_caption` | `voice_unity_bridge.py` | `VERIFIED` |
| **F-14** | Standalone LLM Safety Assistant & Trainer | Uses `ollama` (`llama3.2:1b`) for open-ended safety tips and scored scenario evaluation (`fire`, `welding`). | Manual Python CLI launch (`assistant.py`, `training.py`, `live.py`). | Terminal stdout / Piper audio / legacy UDP (`training.py`) | `assistant.py`, `training.py`, `live.py` | `VERIFIED` (standalone) |
| **F-15** | Idempotent Editor Auto-Build & Asset Watchers | Automatically builds/wires worker rig, cylinders, hoses, camera, extinguisher, fire system, MCB box, HUD, scenarios, and Mixamo animations on domain reload or menu click. | `[InitializeOnLoad]` or `Tools > Welding Training > *` menu items. | Unity Editor Console & `Temp/welding_build_log.txt` | `Assets/Editor/WeldingTraining/*.cs`, `FireAlarmPromptSetup.cs` | `VERIFIED` |

---

## 2. Source-Code References

- All 15 scripts in `Assets/Scripts/`
- All 14 scripts in `Assets/Editor/`
- All 5 Python scripts in `voice-safety-trainer/`

---

## 3. Related Documents

- [Functional Requirements](../02-REQUIREMENTS-AND-USERS/functional-requirements.md)
- [Feature-Wise Working](../04-WORKING-AND-WORKFLOWS/feature-wise-working.md)
- [Source Code Reference](../12-REFERENCE-AND-APPENDICES/source-code-reference.md)
