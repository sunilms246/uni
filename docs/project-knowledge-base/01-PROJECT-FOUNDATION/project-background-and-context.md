# Project Background and Context

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Trace the evolution and architectural context of `Mynew` using verified Git history, existing documentation, and repository artifacts.

---

## 1. Repository & Development Evolution (Verified via `git log`)

The Git commit history on branch `main` (remote `origin`: `https://github.com/sunilms246/uni.git`) reveals five milestones showing how the simulator evolved from a base Unity URP scene into an integrated multi-scenario voice-guided training system:

| Commit Hash | Message | Key Architectural Additions |
|---|---|---|
| `a6c1f62` | `Initial commit: welding training scene with gitignore` | Base Unity 6 (`6000.6.2f1`) URP project, `SampleScene.unity`, `WeldingTrainingRoom`, `GasCylinderBuilder`, `XBotWorkerSetup`, `MixamoAnimationImporter`, `PlayerAnimatorBuilder`, `FirstPersonCameraSetup`, `TorchPickup`, `HoseRig`, `TubeMeshFactory`. |
| `cd53fb5` | `Make emergency button player-reachable and a working toggle` | Positioned `EmergencyButton` on `Wall_West` beside `FireExtinguisher` and updated `EmergencyButtonPress.cs` to toggle/silence active fire alarms (`F` key). |
| `3381cbd` | `fire add` | Expanded fire emergency assets/configurations (`FireEmergencyBuilder`, `FireEmergencySystem`, `FireExtinguisherBuilder`, `FireAlarmPromptSetup`, `make_alarm.py`). |
| `e45e160` | `torch handling` | Refined `TorchPickup.cs` placement logic (`PlaceInFrontOfPlayerOnTable` raycasting onto `WeldBench_Top` and `WeldingMachine`, resting position, and floor drop). |
| `88998f7` | `feat: implement safety training scenario progression, voice integration HUD, and update .gitignore` | Added `ScenarioProgressionManager.cs`, `VoiceHUDController.cs`, `GasLeakScenario.cs`, `ElectricMCBBox.cs`, `ElectricMCBBoxBuilder.cs`, `FireExtinguisherInteraction.cs`, `GasLeakSetup.cs`, `ScenarioProgressionSetup.cs`, `VoiceHUDSetup.cs`, and `voice-safety-trainer/` integration. |

---

## 2. Two-Stage Voice Subsystem Context

Inspecting `voice-safety-trainer/` reveals two distinct generations of Python scripts:

1. **Earlier / Standalone Prototypes (`live.py`, `assistant.py`, `training.py`, `test_tts.py`):**
   - Documented in `voice-safety-trainer/README.md` as *"Voice-Driven VR Safety Training for Construction Workers"*.
   - Combined `faster-whisper` + `ollama` (`llama3.2:1b`) + `piper-tts`.
   - `training.py` introduced a prototype UDP protocol on ports `5005`/`5006` (`type: "scenario"`, `type: "feedback"`, `type: "coach"`).
2. **Active Production Unity Bridge (`voice_unity_bridge.py` + `run_voice_bridge.bat`):**
   - Documented in `voice-safety-trainer/VOICE_INTEGRATION_GUIDE.md`.
   - Replaces LLM latency with deterministic keyword matching (`EMERGENCY_RULES`) and adds a 3-stage acoustic/VAD/hallucination filter plus bidirectional `speak`, `ping`, `toggle_mute`, `player_caption`, `system_caption`, and `status` UDP packets synchronized with `VoiceHUDController.cs`.

---

## 3. Existing Pre-Commit Working Tree State (Baseline)

At the start of documentation (`HEAD = 88998f7`), three files already carried uncommitted local edits in the working tree:
- `Assets/Animations/PlayerAnimator.controller`
- `Assets/Materials/WeldingTraining/FireExtinguisher_Label.mat`
- `Assets/Scenes/SampleScene.unity`

Additionally, `.gitignore` ignores `/My project/` (a nested/duplicate Unity project folder), `Assets/Screenshots/` (captured automation screenshots), and `WeldingTraining.PlayModeTests.csproj` (which still references a removed `Assets/Tests/PlayMode/` folder).

---

## 4. Source-Code References

- Git commit log (`a6c1f62` → `88998f7`)
- `voice-safety-trainer/README.md`
- `voice-safety-trainer/VOICE_INTEGRATION_GUIDE.md`
- `.gitignore`
- `Assets/Readme.asset` (URP Empty Template origin artifact)

---

## 5. Related Documents

- [Project Overview](./project-overview.md)
- [Release History and Open Questions](../12-REFERENCE-AND-APPENDICES/release-history-and-open-questions.md)
- [Architecture Decision Records](../12-REFERENCE-AND-APPENDICES/architecture-decision-records.md)
