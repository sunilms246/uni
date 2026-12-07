# Future Enhancements and Roadmap

**Implementation Status:** `PLANNED` / Recommended (documented from codebase gaps; NOT implemented)  
**Document Purpose:** Outline verified optimization opportunities and architectural enhancements suggested by inspecting `Mynew`.

---

## 1. High-Priority Bug Fixes & Technical Debt Resolution (Recommended)

1. **Fix `ElectricMCBBox._mainIsoHandle` Path:** Align `"Interior/Main_Isolator/ToggleHandle"` (`ElectricMCBBox.cs` L551) with `"Interior/Main_Isolator_3Phase/ToggleHandle"` (`ElectricMCBBoxBuilder.cs` L256) so the main 3-phase isolator lever physically drops when tripped.
2. **Fix `WorkerProceduralWalk.ApplyLeg` Rest Rotation:** Select `_restRightUpper` for the right leg (`WorkerProceduralWalk.cs` L223).
3. **Restore / Re-author `Assets/Tests/PlayMode/`:** Either recreate `FireProximityTriggerTests.cs` + scenario PlayMode tests or clean up `WeldingTraining.PlayModeTests.csproj`.
4. **Synchronize `EmergencyButtonPress` with `ScenarioProgressionManager`:** Decide whether emergency button press should guide the player to still use the extinguisher or count as an alarm acknowledgment step.
5. **Align Voice Rule 7 Direction & Guide Docs:** Update Rule 7 (`"West door"` → `"North door"`) and `VOICE_INTEGRATION_GUIDE.md` to reflect the borderless `V`-key movie HUD.

---

## 2. Performance & Robustness Improvements (Recommended)

- **Python TTS Queue/Lock & Persistent Piper Session:** Guard `speak_audio()` with a `threading.Lock` or worker queue so concurrent `speak` packets never race on `out.wav`, and load Piper ONNX once in Python memory instead of spawning a subprocess per utterance.
- **Loopback-Only UDP Binding:** Bind `voice_unity_bridge.py` to `("127.0.0.1", 5005)` instead of `0.0.0.0` unless remote LAN operation is intentionally required.
- **Word-Boundary Intent Matching & Drill Context:** Upgrade `find_safety_guidance()` from substring `kw in text_lower` to regex word boundaries (`\b`) and pass Unity's active drill state over UDP so Voice AI answers adapt to Scenario 1, 2, or 3.
- **Reduce Per-Frame Allocations in Unity:** Cache `FireAnchor` transform in `FireExtinguisherInteraction`, reuse a single `UdpClient` in `VoiceHUDController`, and update `ScenarioProgressionManager` objective text only when state/pulse changes meaningfully.

---

## 3. Feature Expansion Opportunities (Not Implemented)

- **VR / XR Interaction Toolkit Support:** Complete the partial `XRController` hooks in `EmergencyButtonPress.cs` and integrate Unity XR Hands/Interaction Toolkit across `TorchPickup`, `FireExtinguisherInteraction`, `GasLeakScenario`, and `ElectricMCBBox`.
- **Trainee Scoring & Session Export:** Bridge the scoring checklist pattern from `training.py` into `ScenarioProgressionManager` (tracking drill completion times, mistakes, and spoken quiz accuracy) with optional JSON/CSV session reports.
- **Interactive Welding Arc & Workpiece Simulation:** Add torch ignition, sparks, and thermal hot-work hazards tied to `FireProximityTrigger`.

---

## 4. Related Documents

- [Known Issues and Technical Debt](./known-issues-and-technical-debt.md)
- [Performance and Scalability](../09-TESTING-AND-QUALITY/performance-and-scalability.md)
- [Security Limitations](../08-SECURITY-AND-PRIVACY/security-limitations.md)
