# Release History and Open Questions

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Record verified Git commit history, version metadata, open technical questions, and explicitly labelled assumptions.

---

## 1. Version & Git Commit History (`main` branch)

- **Bundle Version (`ProjectSettings/ProjectSettings.asset`):** `0.1.0`
- **Git History (`git log`):**
  1. `a6c1f62` — *Initial commit: welding training scene with gitignore*
  2. `cd53fb5` — *Make emergency button player-reachable and a working toggle*
  3. `3381cbd` — *fire add*
  4. `e45e160` — *torch handling*
  5. `88998f7` — *feat: implement safety training scenario progression, voice integration HUD, and update .gitignore*

---

## 2. Pre-Existing Local Working Tree State (At Documentation Baseline)

Three tracked files carry uncommitted local edits predating this documentation effort (left untouched):
- `Assets/Animations/PlayerAnimator.controller`
- `Assets/Materials/WeldingTraining/FireExtinguisher_Label.mat`
- `Assets/Scenes/SampleScene.unity`

---

## 3. Open Questions & Ambiguities

| ID | Question | Context / Evidence |
|---|---|---|
| **OQ-01** | Should `EmergencyButtonPress.Press()` advance or interact with Scenario 1 progression? | Currently pressing `F` at `EmergencyButton` resets `FireEmergencySystem` without completing Scenario 1, stranding `ScenarioProgressionManager` until `R` reset (`EmergencyButtonPress.cs` L63–69). |
| **OQ-02** | Where is `Assets/Tests/PlayMode/FireProximityTriggerTests.cs`? | Referenced in `WeldingTraining.PlayModeTests.csproj` (L55), but absent from disk and Git history. |
| **OQ-03** | Is VR/XR still a planned target for `Mynew`? | `EmergencyButtonPress.cs` contains `XRController` polling (`InteractPressedThisFrame()`), `voice-safety-trainer/README.md` mentions VR, and `XRSettings.asset` exists, but no XR package is in `Packages/manifest.json`. |
| **OQ-04** | Are `assistant.py`, `training.py`, and `live.py` kept for standalone demos or planned to merge with `voice_unity_bridge.py`? | `training.py` uses incompatible UDP packet types (`feedback`, `coach`) compared to `VoiceHUDController.cs`. |
| **OQ-05** | What is the purpose of `/My project/`? | Ignored via `.gitignore` L77 (`# Duplicate / Nested Projects`). |

---

## 4. Labelled Documentation Assumptions

- **Assumption A1:** `voice_unity_bridge.py` is the primary active voice bridge because `run_voice_bridge.bat` launches it and its UDP JSON schema matches `VoiceHUDController.cs` 1:1.
- **Assumption A2:** Windows is the intended runtime OS based on `StandaloneWindows64` in `.csproj` and Windows `.bat` / `venv\Scripts\activate.bat` paths.

---

## 5. Related Documents

- [Project Background and Context](../01-PROJECT-FOUNDATION/project-background-and-context.md)
- [Known Issues and Technical Debt](../11-MAINTENANCE-AND-OPERATIONS/known-issues-and-technical-debt.md)
- [Unity Test and Verification Status](../09-TESTING-AND-QUALITY/unity-test-and-verification-status.md)
