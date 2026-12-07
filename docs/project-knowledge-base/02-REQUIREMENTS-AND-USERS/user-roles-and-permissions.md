# User Roles and Permissions

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document all supported user roles, runtime vs. editor capabilities, authentication status, and permissions matrices based strictly on code evidence.

---

## 1. Authentication & Role Model Overview

`Mynew` **does not implement user authentication, login screens, user accounts, or programmatic role-based access control (RBAC)**. Access separation is purely **operational/environmental** (Runtime Player vs. Unity Editor Developer/Trainer vs. Python Bridge Operator).

---

## 2. Operational User Types

| Role | Environment | Description | Source Evidence |
|---|---|---|---|
| **Trainee (Primary Runtime User)** | Unity Play Mode / Standalone Build + Voice Bridge | Controls the first-person `Worker`, navigates the welding bay, operates torch/extinguisher/valves/MCB/emergency button, speaks safety questions/commands, mutes/unmutes mic (`V`), and restarts drills (`R`). | `WorkerController.cs`, `TorchPickup.cs`, `FireExtinguisherInteraction.cs`, `GasLeakScenario.cs`, `ElectricMCBBox.cs`, `EmergencyButtonPress.cs`, `VoiceHUDController.cs`, `ScenarioProgressionManager.cs` |
| **Safety Instructor / Evaluator (Supervisor)** | Unity Play Mode / Unity Editor | Observes trainee actions and top-left objective checklist; can manually trigger or reset scenarios via hotkeys (`G` for gas leak, `R` for full reset) or Unity Editor menu items (`Tools > Welding Training > *`), or run `training.py` for scored verbal evaluation. | `WeldingTrainingAutoBuild.cs` (L171–227), `ScenarioProgressionSetup.cs` (L26–40), `GasLeakScenario.cs` (L335–346), `voice-safety-trainer/training.py` |
| **Developer / Scene Author** | Unity Editor (`6000.6.2f1`) & Python Environment | Runs or modifies Editor builders (`WeldingTrainingAutoBuild`), imports Mixamo FBX animations, tunes serialized inspector parameters, edits scripts, and starts/stops `voice_unity_bridge.py`. | `Assets/Editor/WeldingTraining/*.cs`, `Assets/Editor/FireAlarmPromptSetup.cs` |

---

## 3. Permissions & Capabilities Matrix

| Action / Capability | Trainee (Built Player) | Trainee / Instructor (Unity Editor Play Mode) | Developer (Unity Editor Edit Mode) |
|---|---|---|---|
| Move, Run, Jump, Look (`WASD`, `Shift`, `Space`, `Mouse`, `Gamepad`) | Allowed | Allowed | N/A |
| Pick up / Drop Welding Torch (`F`) | Allowed | Allowed | N/A |
| Pick up / Spray / Put down Extinguisher (`E`, `Left Click`/`Space`) | Allowed | Allowed | N/A |
| Silence Fire Alarm at Wall Button (`F` within `3 m`) | Allowed | Allowed | N/A |
| Click Emergency Button from any distance (`HandleEditorClick`) | **Not Allowed** (`#if UNITY_EDITOR` stripped) | **Allowed** | N/A |
| Shut Off Gas Cylinder Valves (`E` within `2.4 m`) | Allowed | Allowed | N/A |
| Toggle Gas Leak Test (`G`) | Allowed (runtime key) | Allowed | N/A |
| Trip / Reset Main MCB Breaker (`E` within `2.2 m`) | Allowed | Allowed | N/A |
| Restart All 3 Drills (`R`) | Allowed | Allowed | N/A |
| Toggle Voice Mic Mute (`V`) & Speak Safety Queries | Allowed | Allowed | N/A |
| Trigger/Reset Drills via `Tools > Welding Training` Menu | **Not Available** | Allowed | Allowed (Reset/Build) |
| Rebuild Scene Geometry, Materials, Rig & Animator | **Not Available** | Blocked while Playing | Allowed |
| Modify Scene Serialized Properties / Inspector Fields | **Not Available** | Temporary during Play | Allowed |

---

## 4. Security & Privacy Note

Because there is no user database, password store, or token system, there are no stored user credentials anywhere in the repository. See [Security Architecture](../08-SECURITY-AND-PRIVACY/security-architecture.md) and [Security Limitations](../08-SECURITY-AND-PRIVACY/security-limitations.md) for details.

---

## 5. Related Documents

- [User Personas](./user-personas.md)
- [User Data and Profiles](./user-data-and-profiles.md)
- [Use Cases](./use-cases.md)
