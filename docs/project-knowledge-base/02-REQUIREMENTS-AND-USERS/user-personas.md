# User Personas

**Implementation Status:** `VERIFIED` (personas anonymized and fictionalized; capabilities strictly grounded in source code)  
**Document Purpose:** Provide representative, anonymized user personas illustrating who uses `Mynew` and how their goals map to system features.

> [!NOTE]
> All persona names and backgrounds below are **fictional examples** created for documentation clarity. No real user records or personal data exist in the repository.

---

## Persona 1: Apprentice Welder / Workshop Trainee ("Alex", Fictional)

- **Role:** Trainee (Primary Runtime User)
- **Context:** Newly hired industrial fabrication apprentice learning hot-work and workshop emergency response before entering a live welding bay.
- **Technical Comfort:** Familiar with PC keyboard/mouse (`WASD` + mouse look) or gamepad; prefers hands-free spoken guidance over reading long manuals.
- **Goals in `Mynew`:**
  - Practice locating safety hardware (West wall extinguisher, emergency button, gas cylinder rack, North-Right MCB distribution panel, green Fire Exit door).
  - Experience each emergency sequentially without feeling overwhelmed.
  - Ask natural spoken questions (e.g., *"How do I use the extinguisher?"*, *"Where is the exit?"*) and hear spoken PASS / isolation steps while seeing movie-style captions.
- **Pain Points Addressed:**
  - `ScenarioProgressionManager` presents strictly one emergency at a time with green `✔` feedback.
  - `VoiceHUDController` displays clear subtitles even while loud alarm or gas hiss audio plays.

---

## Persona 2: Workshop Safety Instructor ("Jordan", Fictional)

- **Role:** Safety Instructor / Training Supervisor
- **Context:** Oversees safety onboarding at a vocational training center or industrial facility.
- **Goals in `Mynew`:**
  - Launch `SampleScene` and `run_voice_bridge.bat` for trainee sessions.
  - Observe trainee reactions, use `R` to reset drills between trainees, or press `G` / use `Tools > Welding Training > Trigger Fire Emergency` to demonstrate specific hazards.
  - Optionally run `voice-safety-trainer/training.py` (with Ollama) for verbal recall scoring (`score%` and missed safety steps).

---

## Persona 3: Unity / Python Simulation Developer ("Sam", Fictional)

- **Role:** Developer / Scene Author
- **Context:** Maintains and extends the Unity 6 URP environment, Mixamo character animations, and Python voice bridge.
- **Goals in `Mynew`:**
  - Modify or extend scenarios without breaking `SampleScene.unity` wiring.
  - Rely on `WeldingTrainingAutoBuild`, `XBotWorkerSetup`, `PlayerAnimatorBuilder`, and `WeldingMatUtil` to regenerate rigs, materials, and wiring idempotently.
  - Expand `EMERGENCY_RULES` in `voice_unity_bridge.py` or add new C# hazard scripts.

---

## 4. Related Documents

- [User Roles and Permissions](./user-roles-and-permissions.md)
- [Use Cases](./use-cases.md)
- [User Journeys and Interaction Flow](./user-journeys-and-interaction-flow.md)
