# Maintenance Guide

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Provide safe operational procedures for maintaining scene builders, Mixamo animations, URP materials, and the Python voice bridge.

---

## 1. Routine Maintenance Tasks

### 1.1 Adding or Replacing Mixamo Animations
1. Place new `.fbx` animation files in `Assets/Characters/Animations/`.
2. `WeldingTrainingAutoBuild.AnimationImportWatcher` detects changes automatically and runs `MixamoAnimationImporter.ConfigureAll()`, setting Humanoid avatar (`X Bot.fbx`), enabling `loopTime`, clearing root-motion bake locks, and rebuilding `Assets/Animations/PlayerAnimator.controller`.
3. To force manually: **`Tools > Welding Training > Configure Animation FBX (Re-import)`** followed by **`Build Player Animator`**.

### 1.2 Updating Scene Props Without Breaking Wiring
- Always prefer updating the C# builders in `Assets/Editor/WeldingTraining/` (`FireEmergencyBuilder`, `FireExtinguisherBuilder`, `ElectricMCBBoxBuilder`, `GasCylinderBuilder`) rather than hand-renaming scene objects, because runtime scripts (`FireExtinguisherInteraction`, `GasLeakScenario`, `ElectricMCBBox`) look up objects by exact string name (`"FireAnchor"`, `"GasBottle_Acetylene_Hose"`, `"FaultSparkPoint/SparkParticles"`, etc.).
- After modifying a builder, run **`Tools > Welding Training > Re-run Build Now`**.

### 1.3 Adding New Voice Safety Rules (`voice_unity_bridge.py`)
1. Open `voice-safety-trainer/voice_unity_bridge.py`.
2. Add a dictionary entry to `EMERGENCY_RULES` (L36–73) with `"keywords"` (lowercase strings) and `"reply"` (plain spoken English without Markdown).
3. Restart `run_voice_bridge.bat` and verify via microphone or `test_tts.py`.

### 1.4 Regenerating the Emergency Alarm WAV
- Edit frequency/duration constants in `Assets/Audio/make_alarm.py` and run `python Assets\Audio\make_alarm.py` to overwrite `Assets/Audio/emergency_alarm.wav`.

---

## 2. Backup & Recovery

- **Git Version Control:** All C#, Python, scene, material, and project-setting sources are tracked in Git on branch `main` (`https://github.com/sunilms246/uni.git`).
- **Untracked / Ignored Assets Requiring Separate Backup:**
  - `voice-safety-trainer/voices/en_US-lessac-medium.onnx` (can be re-downloaded via `python -m piper.download_voices en_US-lessac-medium --data-dir voices`).
  - `voice-safety-trainer/venv/` (recreated via `pip install -r requirements.txt`).
  - `Assets/Screenshots/` (local capture PNGs).

---

## 3. Related Documents

- [Editor Automation and Scene Builders](../06-IMPLEMENTATION/editor-automation-and-scene-builders.md)
- [Troubleshooting](./troubleshooting.md)
- [Documentation Maintenance Guide](../12-REFERENCE-AND-APPENDICES/documentation-maintenance-guide.md)
