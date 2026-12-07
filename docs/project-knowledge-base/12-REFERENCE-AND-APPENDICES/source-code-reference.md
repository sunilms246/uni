# Source Code Reference

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Quick cross-reference of key classes, methods, line ranges, and responsibilities across all C# and Python files.

---

## 1. Runtime C# Reference (`Assets/Scripts/`)

| File | Key Symbols & Line Anchors |
|---|---|
| `ScenarioProgressionManager.cs` | `DrillState` (L8), `EnsureAutoRuntimeInstance` (L51), `StartScenario1_FireOutbreak` (L113), `OnFireOutbreakCompleted` (L141), `StartScenario2_GasLeakage` (L168), `OnGasLeakCompleted` (L186), `StartScenario3_ElectricalHazard` (L213), `OnElectricalHazardCompleted` (L231), `ResetAllScenarios` (L248), `BroadcastVoiceAndCaption` (L277), `EnsureObjectiveHUD` (L291), `UpdateObjectiveUI` (L398) |
| `VoiceHUDController.cs` | `CleanOldUI` (L119), `StartNetworkListener` (L137), `ReceiveThreadLoop` (L153), `SendToPython` (L178), `VoicePacket` (L199), `HandleIncomingPacket` (L207), `ShowPlayerSubtitle` (L243), `ShowSystemSubtitle` (L252), `ToggleMute` (L261), `EnsureMovieSubtitleHUD` (L299) |
| `FireAlarmPromptUI.cs` | `Instance` (L11), `ShowPrompt` (L21), `HidePrompt` (L35) |
| `FireEmergencySystem.cs` | `TriggerEmergency` (L190), `ResetEmergency` (L240), `ToggleEmergency` (L266), `SetButtonPressed` (L343), `SetLensColor` (L384), `FlashBeaconRoutine` (L412) |
| `FireExtinguisherInteraction.cs` | `Pickup` (L250), `HandleHeldUsage` (L304), `UpdateSpraying` (L369), `UpdateFireRecovery` (L399), `ApplyFireSuppression` (L409), `CompleteExtinguish` (L429), `PutDown` (L520), `EnsureSprayEffects` (L583), `GenerateExtinguisherHissClip` (L721) |
| `EmergencyButtonPress.cs` | `Press` (L58), `Update` (L85), `InPressRange` (L186), `HandleEditorClick` (L270) |
| `FireProximityTrigger.cs` | `Resolve` (L75), `Update` (L102), `Rearm` (L145), `WithinRange` (L156) |
| `GasLeakScenario.cs` | `EnsureAutoRuntimeInstance` (L63), `EnsureDetachedNozzleAndEffects` (L153), `GenerateHighPressureHissClip` (L306), `HandleRackInteraction` (L358), `TriggerGasLeak` (L395), `ShutOffGasValves` (L475), `ResetScenario` (L526) |
| `ElectricMCBBox.cs` | `ActivateHazard` (L109), `ResetDormant` (L127), `HandleInteraction` (L167), `ToggleIsolation` (L218), `UpdateFaultLed` (L330), `TriggerRandomSpark` (L369), `SparkRoutine` (L377), `GenerateAudioClips` (L585) |
| `TorchPickup.cs` | `Update` (L76), `UpdateHeldTorchHazard` (L142), `PickupTorch` (L170), `DropTorch` (L215), `PlaceInFrontOfPlayerOnTable` (L341) |
| `WorkerController.cs` | `CacheAnimator` (L71), `Update` (L107), `ReadLook` (L134), `ReadMove` (L182), `ReadVertical` (L212), `Teleport` (L229) |
| `WorkerFollowCamera.cs` | `LateUpdate` (L67), `SnapToTarget` (L102) |
| `WorkerProceduralWalk.cs` | `HasAnimatorMotion` (L79), `FindBone` (L112), `LateUpdate` (L167), `ApplyLeg` (L221) |
| `HoseRig.cs` | `Setup` (L66), `LateUpdate` (L83), `Rebuild` (L119) |
| `TubeMeshFactory.cs` | `Resample` (L7), `CatmullRom` (L32), `Build` (L43), `WriteTo` (L50) |

---

## 2. Python Source Reference (`voice-safety-trainer/` & `Assets/Audio/`)

| File | Key Functions / Symbols |
|---|---|
| `voice_unity_bridge.py` | `EMERGENCY_RULES` (L36), `NOISE_HALLUCINATIONS` (L27), `send_to_unity` (L83), `mic_callback` (L95), `speak_audio` (L114), `find_safety_guidance` (L147), `listen_unity_commands` (L156), `main` (L179) |
| `assistant.py` | `HAZARDS` (L17), `speak` (L67), `listen` (L91), `detect_hazard` (L114), `speak_llm` (L125), `main` (L143) |
| `training.py` | `SCENARIOS` (L14), `listen_unity` (L50), `evaluate` (L81), `coach` (L89), `main` (L99) |
| `live.py` | `HAZARDS` (L13), `detect_hazard` (L54), `ask_llm` (L61) |
| `test_tts.py` | `speak` (L5) |
| `Assets/Audio/make_alarm.py` | Generates `emergency_alarm.wav` (L14–61) |

---

## 3. Related Documents

- [File and Folder Reference](../06-IMPLEMENTATION/file-and-folder-reference.md)
- [Complete UDP and Script API Reference](../05-DATABASE-AND-APIS/complete-udp-and-script-api-reference.md)
