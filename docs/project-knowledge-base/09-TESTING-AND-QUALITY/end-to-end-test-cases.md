# End-to-End Test Cases

**Implementation Status:** `VERIFIED` (recommended manual/automated test specification derived from verified source code; not executed)  
**Document Purpose:** Provide repeatable end-to-end test cases covering every drill, input control, and voice bridge flow.

---

## 1. Functional Test Cases

| TC ID | Scenario / Feature | Preconditions | Test Steps | Expected Verified Result |
|---|---|---|---|---|
| **TC-01** | Auto-Start & Scenario 1 Ignition | `SampleScene` Play mode started | Wait `2.0 s` without input | `TopLeftObjectivesPanel` shows `1. Fire Outbreak [IN PROGRESS]`; `FireEffect`, `SmokeEffect`, `FireLight`, `EmergencyRedLight`, `EmergencyButton/Cap`, and `emergency_alarm.wav` activate; `Safety AI` caption & TTS fire. |
| **TC-02** | Torch Pickup & Table Drop | Scenario 1 inactive or before/after fire (`!fireAlarmPriority`) | Approach `Torch` (`<= 2.0 m`), press `F`; aim at `WeldBench_Top` (`<= 2.4 m`), press `F` | Torch attaches to `mixamorig:RightHand`, then rests cleanly on `WeldBench_Top` clamped inside bounds. |
| **TC-03** | Extinguisher Auto-Drops Torch | Worker holding `Torch`, within `2.5 m` of `FireExtinguisher` | Press `E` | `TorchPickup.DropTorch()` runs automatically; `FireExtinguisher` attaches to `HeadPivot` at `(0.24, -0.32, 0.52)`. |
| **TC-04** | Fire Suppression & Recovery | Holding extinguisher, Scenario 1 active | Hold `Left Click` aimed at `FireAnchor` for `1.0 s`, release `1.0 s`, then hold `~2.2 s` | Fire shrinks while spraying, partially recovers on release (`-0.35/s`), then extinguishes at `progress >= 0.88`; `1. Fire Outbreak [COMPLETED] ✔` shown; Scenario 2 starts after `4.0 s`. |
| **TC-05** | Emergency Button Toggle | Scenario 1 active, within `3.0 m` of `EmergencyButton` | Press `F` | Prompt `"Press F to stop fire alarm"` appears and alarm/fire/beacon stop on `F`. *(Note: Scenario 1 remains `InProgress`.)* |
| **TC-06** | Scenario 2 Gas Leak & Shutoff | Scenario 2 active (or press `G`) | Observe `DetachedHoseNozzle` on floor; walk within `2.4 m` of `GasBottleRack`; press `E` | White gas jet & 3D hiss stop; `GasBottle_Acetylene/Handwheel` rotates `(0, 90, 0)`; `2. Gas Leakage [COMPLETED] ✔`; Scenario 3 starts after `4.0 s`. |
| **TC-07** | Scenario 3 MCB Sparks & Trip | Scenario 3 active | Approach `ElectricMCBBox` (`<= 2.2 m`), look within `75°`, press `E` | Sparks, smoke, `SparkLight`, and 50Hz hum stop; `MCB_Switch_5/Toggle` drops; `LED_Fault` turns steady green; `ALL 3 SAFETY DRILLS COMPLETED!` banner appears. |
| **TC-08** | Full Scenario Reset (`R`) | Any drill state | Press `R` | All hazards reset dormant, extinguisher returned if held, all 3 items `[PENDING]`, Scenario 1 restarts after `2.0 s`. |
| **TC-09** | Voice Bridge Mute & Q&A | `run_voice_bridge.bat` running + Unity Playing | Speak `"How do I use the extinguisher?"`; press `V`; speak again | First query shows Cyan `You:` & Gold `Safety AI:` PASS reply + TTS; after `V`, `MIC MUTED` shown and speech ignored. |

---

## 2. Related Documents

- [Testing Strategy](./testing-strategy.md)
- [Use Cases](../02-REQUIREMENTS-AND-USERS/use-cases.md)
- [Feature-Wise Working](../04-WORKING-AND-WORKFLOWS/feature-wise-working.md)
