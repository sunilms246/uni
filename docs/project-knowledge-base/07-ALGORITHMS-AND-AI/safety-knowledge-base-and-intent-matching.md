# Safety Knowledge Base and Intent Matching

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document the deterministic safety rule sets, keyword matching algorithms, and scenario checklists across `voice_unity_bridge.py`, `assistant.py`, `training.py`, and `live.py`.

---

## 1. Active Bridge Knowledge Base (`voice_unity_bridge.py` — `EMERGENCY_RULES`)

`find_safety_guidance(spoken_text)` converts `spoken_text` to lowercase and evaluates 9 ordered rules using substring matching (`if any(kw in text_lower for kw in rule["keywords"])`). The **first** matching rule wins; unmatched speech returns `None` (the assistant stays silent).

| Order | Safety Category | Trigger Keywords | Spoken / Captioned Guidance Summary |
|---|---|---|---|
| 1 | **Fire** | `fire`, `flame`, `flames`, `burning`, `blaze` | Pull emergency alarm, retrieve CO2/dry chemical extinguisher, keep back to exit, aim at base. |
| 2 | **Smoke** | `smoke`, `fume`, `fumes`, `suffocating` | Stay low, do not inhale toxic fumes, evacuate toward emergency exit. |
| 3 | **Extinguisher / PASS** | `extinguisher`, `spray`, `foam`, `co2`, `put out`, `tackle` | PASS protocol (Pull pin, Aim at base, Squeeze trigger, Sweep side to side), keep clear exit behind you. |
| 4 | **Electrical / MCB** | `spark`, `sparks`, `electric`, `shock`, `mcb`, `circuit`, `breaker`, `voltage`, `panel`, `board` | Do not touch metal or use water; isolate power by tripping main circuit breaker on wall panel. |
| 5 | **Gas Cylinder / Leak** | `gas`, `cylinder`, `bottle`, `bottles`, `argon`, `acetylene`, `leak`, `pressure`, `hoses`, `hose` | Turn cylinder valve handwheels clockwise to isolate fuel flow; eliminate ignition sources and ventilate. |
| 6 | **Welding / Hot Work** | `torch`, `welding`, `weld`, `hot work` | Wear protective leather gloves & shade helmet; clear flammables within `10 meters`. |
| 7 | **Evacuation / Exit** | `exit`, `stairs`, `leave`, `run`, `evacuate`, `escape`, `door`, `where do i go`, `where is the door` | Follow green emergency exit signs to the West door; proceed to outdoor assembly point. *(Note: in `SampleScene.unity`, `FireExitDoor_Panel` is actually on `Wall_North` at `(0, 1.18, 3.96)`!)* |
| 8 | **Supervisor / Alarm** | `supervisor`, `call`, `help`, `alarm`, `button`, `emergency` | Logs emergency alert for supervisor and fire response team; stand clear. |
| 9 | **Medical / First Aid** | `hurt`, `injured`, `bleed`, `bleeding`, `fell`, `fall`, `burns`, `medic`, `first aid` | Do not move injured personnel unless in immediate danger; first aid kit next to safety exit. |

---

## 2. Standalone & Legacy Rule Sets

- **`assistant.py` (`HAZARDS`):** Uses **word-token matching** (`text.lower().replace(".", " ").replace(",", " ").split()`) across 6 categories: `FIRE`, `GAS LEAK`, `FALL OR INJURY`, `ELECTRICAL HAZARD`, `COLLAPSE`, `WELDING`.
- **`live.py` (`HAZARDS`):** Substring matching across 6 categories (`FIRE`, `GAS LEAK`, `FALL / INJURY`, `ELECTRICAL`, `COLLAPSE`, `FLOOD / EXPLOSION`).
- **`training.py` (`SCENARIOS`):** Checklist evaluation for `"fire"` (6 required action items) and `"welding"` (7 required action items), computing percentage score.

---

## 3. Related Documents

- [Python Voice Bridge Implementation](../06-IMPLEMENTATION/python-voice-bridge-implementation.md)
- [Known Issues and Technical Debt](../11-MAINTENANCE-AND-OPERATIONS/known-issues-and-technical-debt.md)
