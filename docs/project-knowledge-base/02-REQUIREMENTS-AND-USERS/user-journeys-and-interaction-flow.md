# User Journeys and Interaction Flow

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Trace the complete trainee journey from application launch through all three safety drills, showing UI feedback, spatial navigation, and voice synchronization at every step.

---

## 1. Complete Trainee Session Journey

```mermaid
flowchart TD
    Start["1. Launch voice_unity_bridge.py + Unity SampleScene Play"] --> Init["2. Initial Delay (2.0 s)<br/>Top-Left HUD: All 3 Pending<br/>Top-Right: MIC ACTIVE"]
    Init --> S1["3. Scenario 1 Active: Fire Outbreak<br/>Flames + Beacon + Alarm + Voice PASS Prompt"]
    S1 --> S1A["4. Walk to West Wall, press E to grab FireExtinguisher"]
    S1A --> S1B["5. Aim at FireAnchor, hold Left Click / Space (~2.2 s)"]
    S1B --> S1Done["6. Fire Extinguished! Scenario 1 [COMPLETED ✔]<br/>4.0 s transition pause"]
    S1Done --> S2["7. Scenario 2 Active: Gas Leakage<br/>Acetylene hose detaches to floor + White jet + Hiss"]
    S2 --> S2A["8. Run to GasBottleRack (Northwest), press E to close valves"]
    S2A --> S2Done["9. Valves Isolated! Scenario 2 [COMPLETED ✔]<br/>4.0 s transition pause"]
    S2Done --> S3["10. Scenario 3 Active: Electrical Hazard<br/>415V MCB Box sparks + 50Hz hum + Pulsing Red LED"]
    S3 --> S3A["11. Approach MCB (Wall_North_Right), look at panel, press E"]
    S3A --> S3Done["12. Breaker Tripped! LED turns Green<br/>Scenario 3 [COMPLETED ✔] + 'ALL 3 SAFETY DRILLS COMPLETED!'"]
    S3Done --> Reset["13. Optional: Press R anytime to reset and replay"]
```

---

## 2. Spatial Room Layout & Navigation Map (`WeldingTrainingRoom`)

Based on world coordinates verified in `SampleScene.unity` and Editor builders:

| Zone / Object | Approximate Position (`X, Y, Z`) | Trainee Interaction |
|---|---|---|
| **Worker Spawn** | `(0.5, 0.0, -2.14)` | Starts near welding bench (`WeldBench_Top` / `WeldBench_LegB` around `Z = -2.05`). |
| **Welding Torch** | Resting on bench / `TorchRestingPosition` | `F` within `2.0 m` to pick up / put down. |
| **Fire Anchor & Flames** | `(-3.2, 0.4, 2.45)` (in front of Argon/CO2 bottles) | Aim extinguisher spray within `65°` cone & `12 m` range. |
| **Fire Extinguisher** | `(-5.91, 1.1, -1.0)` on `Wall_West` | `E` within `2.5 m` to arm/return. |
| **Emergency Button & Red Beacon** | `(-5.98, 1.15, -0.55)` & `(-5.945, 1.80, -1.0)` on `Wall_West` | `F` within `3.0 m` to toggle/silence fire alarm. |
| **Gas Cylinder Rack & Bottles** | Rack `(-3.2, 0.1, 3.0)`, Bottles `X = -3.50, -2.90, -2.30, Z = 3.0` | `E` within `2.4 m` to shut off cylinder valves. |
| **Electric MCB Box** | `(4.55, 1.68, 3.94)` on `Wall_North_Right`, facing `-Z` | `E` within `2.2 m` (facing within `75°`) to trip breaker. |
| **Fire Exit Door** | `(0.0, 1.18, 3.96)` on `Wall_North` | Visual evacuation landmark referenced by Voice AI. |

---

## 3. Interaction Priority & Key Conflict Resolution

- **`E` Key (Equipment & Isolation):** Shared by `FireExtinguisherInteraction`, `GasLeakScenario`, and `ElectricMCBBox` because the three props sit in spatially separated zones (`X = -5.91`, `X = -3.2`, `X = +4.55`), avoiding overlap.
- **`F` Key (Torch vs. Emergency Button):** `TorchPickup.cs` explicitly checks `bool fireAlarmPriority = _fireSystem != null && _fireSystem.IsActive;` (Line 104). While a fire alarm is active, torch pickup/drop prompts and `F` handling yield to `EmergencyButtonPress.cs` so the trainee can silence the alarm instead of dropping/picking up the torch.
- **`Left Click` / `Space`:** `Space` triggers jump in `WorkerController.ReadVertical()`, AND also sprays the extinguisher when `FireExtinguisherInteraction` is held. `Left Click` sprays the extinguisher without jumping.
- **`V` Key:** Global voice mic mute toggle (`VoiceHUDController`).
- **`R` Key:** Global scenario reset (`ScenarioProgressionManager`).
- **`G` Key:** Independent gas leak test toggle (`GasLeakScenario`).

---

## 4. Related Documents

- [Use Cases](./use-cases.md)
- [Input Bindings and Controls](../05-DATABASE-AND-APIS/input-bindings-and-controls.md)
- [End-to-End Workflow](../04-WORKING-AND-WORKFLOWS/end-to-end-workflow.md)
