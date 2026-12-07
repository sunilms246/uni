# Testing Strategy

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document the actual testing mechanisms present in `Mynew`, distinguishing existing test hooks, missing PlayMode test files, and recommended tests.

---

## 1. Current Testing Landscape

| Testing Layer | Repository Evidence | Actual Status |
|---|---|---|
| **Unity PlayMode Tests** | `WeldingTraining.PlayModeTests.csproj` (references `Assets\Tests\PlayMode\FireProximityTriggerTests.cs` and `WeldingTraining.PlayModeTests.asmdef`); `com.unity.test-framework` `1.8.0` in `Packages/manifest.json`. | **Missing Source:** `Assets/Tests/` does not exist on disk (`Test-Path "Assets\Tests" == False`). No automated tests can be executed from the current repo state. |
| **Unity EditMode Tests** | None | **Not Implemented** |
| **Manual Play-Mode Editor Menu Triggers** | `Tools > Welding Training > Trigger Fire Emergency`, `Reset Fire Emergency`, `Trigger Gas Leak`, `Reset Gas Leak`, `Reset All Drills (Start Scenario 1)`. | `VERIFIED` (Implemented in `WeldingTrainingAutoBuild.cs` & `ScenarioProgressionSetup.cs`) |
| **Runtime Hotkey Test Triggers** | `G` key (`GasLeakScenario` toggle), `R` key (`ScenarioProgressionManager` full reset), `V` key (`VoiceHUDController` mute toggle), Editor Left Click (`EmergencyButtonPress.HandleEditorClick`). | `VERIFIED` |
| **Visual Verification Screenshots** | `Assets/Screenshots/` (contains ~49 PNG screenshots from prior manual/MCP visual checks, e.g., `Fire_Emergency_Active.png`, `MCB_Worker_POV.png`, `Torch_Workbench_Clean.png`). | `VERIFIED` (Static artifacts from past authoring; gitignored) |
| **Python Audio/TTS Smoke Test** | `voice-safety-trainer/test_tts.py` | `VERIFIED` (Standalone Piper TTS test; **not** executed during documentation audit) |
| **Python Unit Tests (`pytest`)** | None | **Not Implemented** |

---

## 2. Recommended Testing Strategy (Not Yet Implemented)

1. Restore or author PlayMode NUnit tests in `Assets/Tests/PlayMode/` (matching `WeldingTraining.PlayModeTests.csproj` or regenerating `.csproj`) covering `ScenarioProgressionManager`, `FireProximityTrigger`, `FireExtinguisherInteraction`, `GasLeakScenario`, and `ElectricMCBBox`.
2. Add Python `pytest` unit tests for `voice_unity_bridge.py` (`calculate_rms`, `clean_text`, `find_safety_guidance`, `NOISE_HALLUCINATIONS`, UDP JSON parsing).

---

## 3. Related Documents

- [Unity Test and Verification Status](./unity-test-and-verification-status.md)
- [Voice Bridge and Audio Testing](./voice-bridge-and-audio-testing.md)
- [End-to-End Test Cases](./end-to-end-test-cases.md)
