# Contribution Guidelines

**Implementation Status:** `VERIFIED` (derived from repository conventions, `.gitignore`, and Editor tooling)  
**Document Purpose:** Guide developers and AI agents contributing safely to `Mynew`.

---

## 1. Repository & Branch Workflow

- **Primary Branch:** `main` (`origin`: `https://github.com/sunilms246/uni.git`).
- **Commit Style:** Conventional-style messages observed in `git log` (e.g., `feat: ...`, `docs: ...`).
- **Do Not Commit Ignored/Local Artifacts:** Never force-add `Library/`, `Temp/`, `UserSettings/`, `Assets/Screenshots/`, `/My project/`, `voice-safety-trainer/venv/`, `voice-safety-trainer/voices/`, `*.csproj`, or `opencode.json`.

---

## 2. Unity Scene & Script Conventions

1. **Namespaces:** Place new welding training runtime scripts in `namespace WeldingTraining` (`Assets/Scripts/`) and editor tooling in `namespace WeldingTraining.EditorTools` (`Assets/Editor/WeldingTraining/`).
2. **Idempotent Builders:** Any new Editor builder under `Assets/Editor/WeldingTraining/` should look up existing GameObjects by name before creating them, support `Undo`, store generated materials via `WeldingMatUtil`, and hook into `WeldingTrainingAutoBuild.Run()`.
3. **Preserve Scene Names Used by Runtime Lookups:** Do not rename `"Worker"`, `"HeadPivot"`, `"FireEmergency"`, `"FireAnchor"`, `"FireExtinguisher"`, `"EmergencyButton"`, `"EmergencyRedLight"`, `"GasBottleRack"`, `"GasBottle_Acetylene"`, `"GasBottle_Acetylene_Hose"`, `"WeldBench_Top"`, `"WeldingMachine"`, or `"ElectricMCBBox"` without updating all runtime `GameObject.Find` / `transform.Find` callers.
4. **Input System:** Use `UnityEngine.InputSystem` (`Keyboard.current`, `Mouse.current`, `Gamepad.current`), as `activeInputHandler` is set to `1` (Input System Package).

---

## 3. Python Voice Trainer Conventions

- Pin or document any new packages in `voice-safety-trainer/requirements.txt`.
- Keep all inference offline-capable unless explicitly introducing an optional mode.
- Synchronize any new UDP packet `type` changes between `voice-safety-trainer/voice_unity_bridge.py` and `Assets/Scripts/VoiceHUDController.cs`.

---

## 4. Related Documents

- [Maintenance Guide](./maintenance-guide.md)
- [Documentation Maintenance Guide](../12-REFERENCE-AND-APPENDICES/documentation-maintenance-guide.md)
