# Documentation Maintenance Guide

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Instruct future developers and AI coding agents on how to keep the `docs/project-knowledge-base/` documentation synchronized with code changes.

---

## 1. Documentation Ownership & Location

- **Root Directory:** `docs/project-knowledge-base/`
- **Entry Point:** [`00-DOCUMENTATION-INDEX.md`](../00-DOCUMENTATION-INDEX.md)
- **Status Tracker:** [`DOCUMENTATION-STATUS.md`](../DOCUMENTATION-STATUS.md)

---

## 2. When to Update Which Documents

| Code / Config Change | Documentation Files to Update |
|---|---|
| Added/modified runtime scripts in `Assets/Scripts/` | `03-SYSTEM-ARCHITECTURE/architecture-components.md`, `04-WORKING-AND-WORKFLOWS/module-wise-working.md`, `05-DATABASE-AND-APIS/complete-udp-and-script-api-reference.md`, `06-IMPLEMENTATION/file-and-folder-reference.md`, `12-REFERENCE-AND-APPENDICES/source-code-reference.md` |
| Changed `ScenarioProgressionManager` drills or timings | `01-PROJECT-FOUNDATION/project-features-inventory.md`, `02-REQUIREMENTS-AND-USERS/use-cases.md`, `04-WORKING-AND-WORKFLOWS/complete-project-working.md`, `12-REFERENCE-AND-APPENDICES/configuration-reference.md` |
| Modified UDP JSON packet schemas (`VoiceHUDController.cs` / `voice_unity_bridge.py`) | `04-WORKING-AND-WORKFLOWS/udp-protocol-and-message-lifecycle.md`, `05-DATABASE-AND-APIS/udp-api-overview.md`, `05-DATABASE-AND-APIS/complete-udp-and-script-api-reference.md` |
| Changed `EMERGENCY_RULES`, Whisper model, or Piper voice | `07-ALGORITHMS-AND-AI/safety-knowledge-base-and-intent-matching.md`, `07-ALGORITHMS-AND-AI/speech-recognition-and-vad-pipeline.md`, `07-ALGORITHMS-AND-AI/tts-and-llm-coaching-pipeline.md` |
| Added Editor builders (`Assets/Editor/WeldingTraining/`) | `06-IMPLEMENTATION/editor-automation-and-scene-builders.md`, `06-IMPLEMENTATION/procedural-3d-geometry-and-materials.md` |
| Fixed items in `known-issues-and-technical-debt.md` | Move resolved items out of `11-MAINTENANCE-AND-OPERATIONS/known-issues-and-technical-debt.md` and update affected module docs |
| Added PlayMode/EditMode/pytest tests | `09-TESTING-AND-QUALITY/testing-strategy.md`, `09-TESTING-AND-QUALITY/unity-test-and-verification-status.md` |

---

## 3. Verification Checklist After Documentation Edits

1. Verify all relative Markdown links resolve to existing files in `docs/project-knowledge-base/`.
2. Verify status tags (`VERIFIED`, `PARTIALLY VERIFIED`, `PLANNED`, `IN PROGRESS`, `UNKNOWN`, `NOT APPLICABLE`) match actual code.
3. Verify no passwords, API keys, or real personal user data were introduced.
4. Update `00-DOCUMENTATION-INDEX.md` if files are added, renamed, or removed.

---

## 4. Related Documents

- [Documentation Index](../00-DOCUMENTATION-INDEX.md)
- [Contribution Guidelines](../11-MAINTENANCE-AND-OPERATIONS/contribution-guidelines.md)
