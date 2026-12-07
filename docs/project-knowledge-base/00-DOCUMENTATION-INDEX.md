# Documentation Index — `Mynew` Project Knowledge Base

**Project Name:** `Mynew` (Industrial Welding Safety Training Simulator & Offline AI Voice Safety Bridge)  
**Unity Version:** `6000.6.2f1` (URP `17.6.0`) | **Python Bridge:** `voice-safety-trainer` (`faster-whisper` + `piper-tts`)  
**Knowledge Base Root:** `docs/project-knowledge-base/`  
**Status Tracker:** [`DOCUMENTATION-STATUS.md`](./DOCUMENTATION-STATUS.md)

---

## Purpose of This Knowledge Base

This knowledge base is the permanent, source-verified technical reference for `Mynew`. A new developer, evaluator, or AI coding agent can use these documents to understand **what** the system is, **why** it exists, **how** every Unity drill, Editor builder, procedural algorithm, and Python voice pipeline works internally, and **how** to install, run, test, and extend the project without altering existing application code.

---

## Status Labels Used Across Documents

| Status | Meaning |
|---|---|
| `VERIFIED` | Confirmed directly in source code, scene files, or project configuration |
| `PARTIALLY VERIFIED` | Partial implementation evidence exists on disk |
| `PLANNED` | Documented/recommended future enhancement (not implemented) |
| `IN PROGRESS` | Evidence of incomplete implementation |
| `UNKNOWN` | Insufficient information available in the repository |
| `NOT APPLICABLE` | Concept does not apply to this architecture |

---

## Complete Directory Structure

```text
docs/project-knowledge-base/
├── 00-DOCUMENTATION-INDEX.md
├── DOCUMENTATION-STATUS.md
├── 01-PROJECT-FOUNDATION/          (8 documents)
├── 02-REQUIREMENTS-AND-USERS/      (7 documents)
├── 03-SYSTEM-ARCHITECTURE/         (8 documents)
├── 04-WORKING-AND-WORKFLOWS/       (8 documents)
├── 05-DATABASE-AND-APIS/           (6 documents)
├── 06-IMPLEMENTATION/              (8 documents)
├── 07-ALGORITHMS-AND-AI/           (7 documents)
├── 08-SECURITY-AND-PRIVACY/        (5 documents)
├── 09-TESTING-AND-QUALITY/         (5 documents)
├── 10-INSTALLATION-AND-DEPLOYMENT/ (6 documents)
├── 11-MAINTENANCE-AND-OPERATIONS/  (6 documents)
└── 12-REFERENCE-AND-APPENDICES/    (7 documents)
```

---

## Complete Document Catalog (83 Files)

### 01 — Project Foundation
1. [Project Overview](./01-PROJECT-FOUNDATION/project-overview.md) — High-level business and technical summary of `Mynew`.
2. [Project Vision and Mission](./01-PROJECT-FOUNDATION/project-vision-and-mission.md) — Core mission and offline-first engineering principles.
3. [Problem Statement](./01-PROJECT-FOUNDATION/problem-statement.md) — Safety training and technical integration problems solved.
4. [Project Objectives](./01-PROJECT-FOUNDATION/project-objectives.md) — Verified main and specific implementation objectives.
5. [Project Scope](./01-PROJECT-FOUNDATION/project-scope.md) — In-scope, dormant/partial, and out-of-scope features.
6. [Project Boundaries](./01-PROJECT-FOUNDATION/project-boundaries.md) — Workstation, network, persistence, and audio boundaries.
7. [Project Background and Context](./01-PROJECT-FOUNDATION/project-background-and-context.md) — Git evolution (`a6c1f62` → `88998f7`) and dual-generation Python context.
8. [Project Features Inventory](./01-PROJECT-FOUNDATION/project-features-inventory.md) — Master table of all 15 features and their status.

### 02 — Requirements and Users
9. [Functional Requirements](./02-REQUIREMENTS-AND-USERS/functional-requirements.md) — 17 verified functional requirements (`FR-01`–`FR-17`).
10. [Non-Functional Requirements](./02-REQUIREMENTS-AND-USERS/non-functional-requirements.md) — Performance budgets, offline privacy, usability, and idempotency.
11. [User Roles and Permissions](./02-REQUIREMENTS-AND-USERS/user-roles-and-permissions.md) — Trainee, Instructor, and Developer capabilities matrix.
12. [User Personas](./02-REQUIREMENTS-AND-USERS/user-personas.md) — Anonymized fictional personas for training, instruction, and development.
13. [User Data and Profiles](./02-REQUIREMENTS-AND-USERS/user-data-and-profiles.md) — Transient runtime state and ephemeral voice audio handling.
14. [Use Cases](./02-REQUIREMENTS-AND-USERS/use-cases.md) — 9 detailed use cases (`UC-01`–`UC-09`) with Mermaid diagram.
15. [User Journeys and Interaction Flow](./02-REQUIREMENTS-AND-USERS/user-journeys-and-interaction-flow.md) — Spatial room map, session flow, and key priority rules.

### 03 — System Architecture
16. [System Context](./03-SYSTEM-ARCHITECTURE/system-context.md) — Hardware, OS, Unity, Python, and optional Ollama/MCP boundaries.
17. [System Architecture](./03-SYSTEM-ARCHITECTURE/system-architecture.md) — Dual-process runtime and Editor build pipeline architecture.
18. [Architecture Components](./03-SYSTEM-ARCHITECTURE/architecture-components.md) — Catalog of all 15 runtime, 14 editor, and 5 Python components.
19. [Module Architecture](./03-SYSTEM-ARCHITECTURE/module-architecture.md) — C# assemblies, namespaces (`WeldingTraining`, global, `EditorTools`), and dependency graph.
20. [Project Directory Structure](./03-SYSTEM-ARCHITECTURE/project-directory-structure.md) — Complete repository tree on disk.
21. [Technology Stack](./03-SYSTEM-ARCHITECTURE/technology-stack.md) — Exact Unity 6, URP, Input System, and Python package versions.
22. [Component Relationships](./03-SYSTEM-ARCHITECTURE/component-relationships.md) — Singletons, serialized inspector wiring, and `GameObject.Find` couplings.
23. [System Design Decisions](./03-SYSTEM-ARCHITECTURE/system-design-decisions.md) — Verified design choices (`DD-01`–`DD-07`) and trade-offs.

### 04 — Working and Workflows
24. [Complete Project Working](./04-WORKING-AND-WORKFLOWS/complete-project-working.md) — Master runtime lifecycle and `DrillState` progression diagram.
25. [Application Initialization](./04-WORKING-AND-WORKFLOWS/application-initialization.md) — Editor `[InitializeOnLoad]` and runtime `Awake`/`Start` trace.
26. [End-to-End Workflow](./04-WORKING-AND-WORKFLOWS/end-to-end-workflow.md) — Step-by-step fire extinguishment and spoken voice Q&A flows.
27. [Data Flow](./04-WORKING-AND-WORKFLOWS/data-flow.md) — Input, audio PCM, UDP JSON, and procedural mesh data pipelines.
28. [Module-Wise Working](./04-WORKING-AND-WORKFLOWS/module-wise-working.md) — Internal mechanics of each C# runtime module.
29. [Feature-Wise Working](./04-WORKING-AND-WORKFLOWS/feature-wise-working.md) — Inputs, validation, processing, and failure modes per feature.
30. [UDP Protocol and Message Lifecycle](./04-WORKING-AND-WORKFLOWS/udp-protocol-and-message-lifecycle.md) — Ports `5005`/`5006` socket lifecycle and sequence diagram.
31. [Error and Exception Flow](./04-WORKING-AND-WORKFLOWS/error-and-exception-flow.md) — Exception handling, fallback resolution, and TTS error recovery.

### 05 — Data Models, State & APIs
32. [State and Storage Architecture](./05-DATABASE-AND-APIS/state-and-storage-architecture.md) — In-memory state, YAML asset persistence, and non-applicable DB status.
33. [Scene and Asset Schema](./05-DATABASE-AND-APIS/scene-and-asset-schema.md) — `SampleScene.unity` hierarchy, coordinates, and serialized overrides.
34. [UDP API Overview](./05-DATABASE-AND-APIS/udp-api-overview.md) — Localhost UDP JSON transport overview (no REST/HTTP API).
35. [Complete UDP and Script API Reference](./05-DATABASE-AND-APIS/complete-udp-and-script-api-reference.md) — Full JSON payload specs and all public C# APIs.
36. [Input Bindings and Controls](./05-DATABASE-AND-APIS/input-bindings-and-controls.md) — Verified Keyboard/Mouse/Gamepad bindings vs. `InputSystem_Actions`.
37. [Validation and Safety Rules](./05-DATABASE-AND-APIS/validation-and-safety-rules.md) — Range/angle checks, `OnValidate` clamping, and 4-stage STT validation.

### 06 — Unity & Python Implementation
38. [Unity Client Architecture](./06-IMPLEMENTATION/unity-client-architecture.md) — URP, physics, lifecycle callbacks, and script inventory.
39. [Unity UI and HUD System](./06-IMPLEMENTATION/unity-ui-and-hud-system.md) — `MovieSubtitleCanvas`, `TopLeftObjectivesPanel`, and `FireAlarmPromptCanvas`.
40. [Player Controller, Camera and Animation](./06-IMPLEMENTATION/player-controller-camera-and-animation.md) — `WorkerController`, `HeadPivot`, `WorkerFollowCamera`, Mixamo rig & Animator.
41. [Procedural 3D Geometry and Materials](./06-IMPLEMENTATION/procedural-3d-geometry-and-materials.md) — Primitive assemblies, swept hoses, and `WeldingMatUtil` URP materials.
42. [Editor Automation and Scene Builders](./06-IMPLEMENTATION/editor-automation-and-scene-builders.md) — `WeldingTrainingAutoBuild` and all 20 `Tools/` menu commands.
43. [Python Voice Bridge Implementation](./06-IMPLEMENTATION/python-voice-bridge-implementation.md) — Threading, audio loop, and Piper subprocess in `voice_unity_bridge.py`.
44. [Standalone Voice Trainer Variants](./06-IMPLEMENTATION/standalone-voice-trainer-variants.md) — Comparison of `assistant.py`, `training.py`, `live.py`, and `test_tts.py`.
45. [File and Folder Reference](./06-IMPLEMENTATION/file-and-folder-reference.md) — Complete file-by-file directory reference.

### 07 — Algorithms and AI/ML
46. [Algorithms and Business Logic](./07-ALGORITHMS-AND-AI/algorithms-and-business-logic.md) — Suppression math, flicker, head-yaw deadzone, table raycast, arc RNG.
47. [Procedural Audio and Mesh Algorithms](./07-ALGORITHMS-AND-AI/procedural-audio-and-mesh-algorithms.md) — DSP audio synthesis clips and Catmull-Rom parallel-transport tubes.
48. [AI/ML System Architecture](./07-ALGORITHMS-AND-AI/ai-ml-system-architecture.md) — `faster-whisper`, Silero VAD, `piper-tts`, and optional `ollama`.
49. [Speech Recognition and VAD Pipeline](./07-ALGORITHMS-AND-AI/speech-recognition-and-vad-pipeline.md) — Audio capture, RMS gate, VAD params, and hallucination filtering.
50. [TTS and LLM Coaching Pipeline](./07-ALGORITHMS-AND-AI/tts-and-llm-coaching-pipeline.md) — Piper ONNX synthesis and Ollama streaming coaching variants.
51. [Safety Knowledge Base and Intent Matching](./07-ALGORITHMS-AND-AI/safety-knowledge-base-and-intent-matching.md) — All 9 `EMERGENCY_RULES` and standalone `HAZARDS` / `SCENARIOS`.
52. [Model Evaluation and Limitations](./07-ALGORITHMS-AND-AI/model-evaluation-and-limitations.md) — Dataset/benchmark absence and 7 verified AI/voice limitations.

### 08 — Security and Privacy
53. [Security Architecture](./08-SECURITY-AND-PRIVACY/security-architecture.md) — Offline trust boundaries and security posture.
54. [Network and IPC Security](./08-SECURITY-AND-PRIVACY/network-and-ipc-security.md) — `0.0.0.0` UDP exposure, JSON handling, and RichText surface.
55. [Privacy and Voice Data Handling](./08-SECURITY-AND-PRIVACY/privacy-and-voice-data-handling.md) — Ephemeral RAM voice buffering and `out.wav` retention.
56. [Secrets and Environment Security](./08-SECURITY-AND-PRIVACY/secrets-and-environment-security.md) — Audit confirming zero credentials/keys and `.gitignore` coverage.
57. [Security Limitations](./08-SECURITY-AND-PRIVACY/security-limitations.md) — 6 verified security limitations (`SEC-01`–`SEC-06`).

### 09 — Testing and Quality
58. [Testing Strategy](./09-TESTING-AND-QUALITY/testing-strategy.md) — Existing manual triggers, missing PlayMode tests, recommended suite.
59. [Unity Test and Verification Status](./09-TESTING-AND-QUALITY/unity-test-and-verification-status.md) — Audit of stale `WeldingTraining.PlayModeTests.csproj`.
60. [Voice Bridge and Audio Testing](./09-TESTING-AND-QUALITY/voice-bridge-and-audio-testing.md) — `test_tts.py`, `live.py`, and manual UDP checklist.
61. [End-to-End Test Cases](./09-TESTING-AND-QUALITY/end-to-end-test-cases.md) — 9 repeatable E2E test specifications (`TC-01`–`TC-09`).
62. [Performance and Scalability](./09-TESTING-AND-QUALITY/performance-and-scalability.md) — Particle/light budgets, rate limits, and per-frame bottlenecks.

### 10 — Installation and Deployment
63. [System Requirements](./10-INSTALLATION-AND-DEPLOYMENT/system-requirements.md) — Windows, Unity `6000.6.2f1`, Python `3.11`, audio hardware.
64. [Installation Guide](./10-INSTALLATION-AND-DEPLOYMENT/installation-guide.md) — Step-by-step Unity + Python venv + Piper voice setup.
65. [Unity and Python Dependencies](./10-INSTALLATION-AND-DEPLOYMENT/unity-and-python-dependencies.md) — Exact `manifest.json` and `requirements.txt` breakdown.
66. [Running the Project](./10-INSTALLATION-AND-DEPLOYMENT/running-the-project.md) — Full Voice+Unity startup, standalone Unity mode, and controls.
67. [Build and Packaging Process](./10-INSTALLATION-AND-DEPLOYMENT/build-and-packaging-process.md) — `WeldingTrainingAutoBuild` and `StandaloneWindows64` packaging.
68. [Deployment and CI/CD Status](./10-INSTALLATION-AND-DEPLOYMENT/deployment-and-ci-cd-status.md) — Local deployment status (Docker/cloud/CI-CD not applicable).

### 11 — Maintenance and Operations
69. [Troubleshooting](./11-MAINTENANCE-AND-OPERATIONS/troubleshooting.md) — Diagnostics and fixes for voice, UDP, animation, and drill issues.
70. [Known Issues and Technical Debt](./11-MAINTENANCE-AND-OPERATIONS/known-issues-and-technical-debt.md) — 7 verified bugs (`BUG-01`–`BUG-07`) and 8 technical debt items.
71. [Maintenance Guide](./11-MAINTENANCE-AND-OPERATIONS/maintenance-guide.md) — Adding animations, editing builders, adding voice rules, backups.
72. [Logging and Diagnostics](./11-MAINTENANCE-AND-OPERATIONS/logging-and-diagnostics.md) — `Temp/welding_build_log.txt`, Unity prefixes, and Python stdout.
73. [Future Enhancements and Roadmap](./11-MAINTENANCE-AND-OPERATIONS/future-enhancements-and-roadmap.md) — Prioritized fixes, optimizations, and XR/scoring roadmap.
74. [Contribution Guidelines](./11-MAINTENANCE-AND-OPERATIONS/contribution-guidelines.md) — Naming, namespaces, builder idempotency, and Git hygiene.

### 12 — Reference and Appendices
75. [Glossary](./12-REFERENCE-AND-APPENDICES/glossary.md) — Domain, Unity, and AI/voice terminology.
76. [Configuration Reference](./12-REFERENCE-AND-APPENDICES/configuration-reference.md) — ProjectSettings, `SampleScene.unity` overrides, Python constants.
77. [Dependency Reference](./12-REFERENCE-AND-APPENDICES/dependency-reference.md) — Complete Unity manifest/lockfile and Python dependency reference.
78. [Source Code Reference](./12-REFERENCE-AND-APPENDICES/source-code-reference.md) — File-by-file symbol and line-range map.
79. [Architecture Decision Records](./12-REFERENCE-AND-APPENDICES/architecture-decision-records.md) — `ADR-001` through `ADR-005`.
80. [Release History and Open Questions](./12-REFERENCE-AND-APPENDICES/release-history-and-open-questions.md) — Git history, pre-existing edits, `OQ-01`–`OQ-05`, assumptions.
81. [Documentation Maintenance Guide](./12-REFERENCE-AND-APPENDICES/documentation-maintenance-guide.md) — Checklist for keeping this knowledge base up to date.

---

## Recommended Reading Paths by Role

### 1. New Developers (General Onboarding)
1. [Project Overview](./01-PROJECT-FOUNDATION/project-overview.md)
2. [System Architecture](./03-SYSTEM-ARCHITECTURE/system-architecture.md)
3. [Installation Guide](./10-INSTALLATION-AND-DEPLOYMENT/installation-guide.md) → [Running the Project](./10-INSTALLATION-AND-DEPLOYMENT/running-the-project.md)
4. [Complete Project Working](./04-WORKING-AND-WORKFLOWS/complete-project-working.md)
5. [Known Issues and Technical Debt](./11-MAINTENANCE-AND-OPERATIONS/known-issues-and-technical-debt.md)

### 2. Unity / Frontend & Gameplay Developers
1. [Unity Client Architecture](./06-IMPLEMENTATION/unity-client-architecture.md)
2. [Unity UI and HUD System](./06-IMPLEMENTATION/unity-ui-and-hud-system.md)
3. [Player Controller, Camera and Animation](./06-IMPLEMENTATION/player-controller-camera-and-animation.md)
4. [Editor Automation and Scene Builders](./06-IMPLEMENTATION/editor-automation-and-scene-builders.md)
5. [Scene and Asset Schema](./05-DATABASE-AND-APIS/scene-and-asset-schema.md)

### 3. Python / AI & Voice Developers
1. [AI/ML System Architecture](./07-ALGORITHMS-AND-AI/ai-ml-system-architecture.md)
2. [Python Voice Bridge Implementation](./06-IMPLEMENTATION/python-voice-bridge-implementation.md)
3. [Speech Recognition and VAD Pipeline](./07-ALGORITHMS-AND-AI/speech-recognition-and-vad-pipeline.md)
4. [Safety Knowledge Base and Intent Matching](./07-ALGORITHMS-AND-AI/safety-knowledge-base-and-intent-matching.md)
5. [Standalone Voice Trainer Variants](./06-IMPLEMENTATION/standalone-voice-trainer-variants.md)
6. [Model Evaluation and Limitations](./07-ALGORITHMS-AND-AI/model-evaluation-and-limitations.md)

### 4. Data, State & Protocol Architects
1. [State and Storage Architecture](./05-DATABASE-AND-APIS/state-and-storage-architecture.md)
2. [Scene and Asset Schema](./05-DATABASE-AND-APIS/scene-and-asset-schema.md)
3. [UDP Protocol and Message Lifecycle](./04-WORKING-AND-WORKFLOWS/udp-protocol-and-message-lifecycle.md)
4. [Complete UDP and Script API Reference](./05-DATABASE-AND-APIS/complete-udp-and-script-api-reference.md)

### 5. Security Reviewers
1. [Security Architecture](./08-SECURITY-AND-PRIVACY/security-architecture.md)
2. [Network and IPC Security](./08-SECURITY-AND-PRIVACY/network-and-ipc-security.md)
3. [Privacy and Voice Data Handling](./08-SECURITY-AND-PRIVACY/privacy-and-voice-data-handling.md)
4. [Secrets and Environment Security](./08-SECURITY-AND-PRIVACY/secrets-and-environment-security.md)
5. [Security Limitations](./08-SECURITY-AND-PRIVACY/security-limitations.md)

### 6. Test / QA Engineers
1. [Testing Strategy](./09-TESTING-AND-QUALITY/testing-strategy.md)
2. [Unity Test and Verification Status](./09-TESTING-AND-QUALITY/unity-test-and-verification-status.md)
3. [Voice Bridge and Audio Testing](./09-TESTING-AND-QUALITY/voice-bridge-and-audio-testing.md)
4. [End-to-End Test Cases](./09-TESTING-AND-QUALITY/end-to-end-test-cases.md)
5. [Known Issues and Technical Debt](./11-MAINTENANCE-AND-OPERATIONS/known-issues-and-technical-debt.md)

### 7. DevOps / Build Engineers
1. [System Requirements](./10-INSTALLATION-AND-DEPLOYMENT/system-requirements.md)
2. [Unity and Python Dependencies](./10-INSTALLATION-AND-DEPLOYMENT/unity-and-python-dependencies.md)
3. [Build and Packaging Process](./10-INSTALLATION-AND-DEPLOYMENT/build-and-packaging-process.md)
4. [Deployment and CI/CD Status](./10-INSTALLATION-AND-DEPLOYMENT/deployment-and-ci-cd-status.md)

### 8. Project Evaluators
1. [Project Overview](./01-PROJECT-FOUNDATION/project-overview.md)
2. [Project Features Inventory](./01-PROJECT-FOUNDATION/project-features-inventory.md)
3. [Use Cases](./02-REQUIREMENTS-AND-USERS/use-cases.md)
4. [End-to-End Workflow](./04-WORKING-AND-WORKFLOWS/end-to-end-workflow.md)
5. [Architecture Decision Records](./12-REFERENCE-AND-APPENDICES/architecture-decision-records.md)

### 9. Future AI Coding Agents
1. [Project Directory Structure](./03-SYSTEM-ARCHITECTURE/project-directory-structure.md)
2. [Component Relationships](./03-SYSTEM-ARCHITECTURE/component-relationships.md)
3. [Source Code Reference](./12-REFERENCE-AND-APPENDICES/source-code-reference.md)
4. [Known Issues and Technical Debt](./11-MAINTENANCE-AND-OPERATIONS/known-issues-and-technical-debt.md)
5. [Contribution Guidelines](./11-MAINTENANCE-AND-OPERATIONS/contribution-guidelines.md)
6. [Documentation Maintenance Guide](./12-REFERENCE-AND-APPENDICES/documentation-maintenance-guide.md)
