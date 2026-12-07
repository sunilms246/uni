# End-to-End Workflow

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Trace real user-to-system interactions step by step across input handling, validation, runtime processing, audio/visual feedback, and voice integration.

---

## 1. End-to-End Interaction: Extinguishing Scenario 1 Fire

1. **Trigger:** `ScenarioProgressionManager.StartInitialDrillDelayed()` waits `2.0 s` and calls `StartScenario1_FireOutbreak()`.
2. **Activation:** `FireEmergencySystem.TriggerEmergency()` enables `FireEffect` & `SmokeEffect` particle systems, sets `FireLight.enabled = true`, depresses `EmergencyButton/Cap` by `0.012 m`, starts `emergencyAlarm` loop, starts `FlashBeaconRoutine()`, and sends Voice AI caption + UDP `speak`.
3. **User Navigation:** Trainee uses `WASD` + `Mouse` (`WorkerController.Update()`) to walk from `(0.5, 0, -2.14)` toward `FireExtinguisher` at `(-5.91, 1.1, -1.0)`.
4. **Proximity Detection & UI Prompt:** Each frame, `FireExtinguisherInteraction.HandleProximityAndPickup()` computes `Vector3.Distance(_worker.position, transform.position)`. When `<= 2.5 m`, `FireAlarmPromptUI.Instance.ShowPrompt("Press E to pick up Fire Extinguisher")` displays bottom-center text.
5. **Pickup Action:** Trainee presses `E` (`Keyboard.current.eKey.wasPressedThisFrame`). `Pickup()`:
   - Checks `TorchPickup.IsHolding`; if true, calls `DropTorch()`.
   - Parents `FireExtinguisher` to `HeadPivot` at local `(0.24, -0.32, 0.52)` and rotation `(12, -20, 6)`.
   - Disables extinguisher `Collider` so player does not self-collide.
   - Updates prompt to `"Hold Left Click to spray | Press E to put down"` and triggers Voice AI `"Extinguisher armed!..."`.
6. **Spraying & Aim Validation:** Trainee walks toward `FireAnchor` (`(-3.2, 0.4, 2.45)`), aims camera, and holds `Left Click` (or `Space`).
   - `StartSpraying()` plays `SprayOrigin` `ParticleSystem` and synthesized hiss `AudioSource`.
   - `UpdateSpraying()` computes `distToFire <= Mathf.Max(12f, maxExtinguishDistance)` and `angleToFire <= Mathf.Max(65f, maxExtinguishAngle)`.
   - While valid, `_extinguishProgress += Time.deltaTime / 2.2f` (`SampleScene` `extinguishDuration = 2.2`).
   - `ApplyFireSuppression()` scales `FireEffect` and `SmokeEffect` by `Mathf.Max(0.05f, 1f - _extinguishProgress)` and dims `FireLight.intensity`.
7. **Completion:** When `_extinguishProgress >= 0.88f` (~`1.94 s` of aimed spray), `CompleteExtinguish()`:
   - Stops spray, restores particle scales to `1.0`, calls `FireEmergencySystem.ResetEmergency()`, explicitly clears particles/beacon/alarm, shows `"Fire Extinguished!"` for `3.5 s`, broadcasts Voice AI praise, and calls `ScenarioProgressionManager.OnFireOutbreakCompleted()`.
8. **Progression Transition:** `ScenarioProgressionManager` marks `fireOutbreakState = DrillState.Completed`, refreshes top-left HUD with green `✔`, broadcasts `"Scenario 1 complete!..."`, and starts `TransitionToScenario2()` (`4.0 s` wait).

---

## 2. End-to-End Interaction: Spoken Voice Query

```mermaid
sequenceDiagram
    participant Trainee
    participant Mic as sounddevice InputStream
    participant Bridge as voice_unity_bridge.py
    participant Unity as VoiceHUDController

    Trainee->>Mic: Speaks "Where is the exit?"
    Mic->>Bridge: float32 frames -> queue q (16 kHz)
    Note over Bridge: Buffer reaches 40,000 samples (2.5s)
    Bridge->>Bridge: calculate_rms(audio) >= 0.015
    Bridge->>Bridge: WhisperModel.transcribe(vad_filter=True)
    Bridge->>Bridge: Check len >= 3 & not in NOISE_HALLUCINATIONS
    Bridge->>Bridge: find_safety_guidance() matches ["exit"]
    Bridge-->>Unity: UDP :5006 {"type":"player_caption","text":"Where is the exit?"}
    Unity->>Unity: Update() dequeues -> ShowPlayerSubtitle() (5.0s Cyan)
    Bridge-->>Unity: UDP :5006 {"type":"status","state":"processing"}
    Bridge->>Bridge: Spawn thread speak_audio(reply)
    Bridge-->>Unity: UDP :5006 {"type":"system_caption","text":"Evacuation route active!..."}
    Bridge-->>Unity: UDP :5006 {"type":"status","state":"speaking"}
    Unity->>Unity: ShowSystemSubtitle() (7.5s Gold) + "AI SPEAKING"
    Bridge->>Bridge: piper -> out.wav -> sd.play() -> sd.wait() -> drain_queue()
    Bridge-->>Unity: UDP :5006 {"type":"status","state":"listening"}
```

---

## 3. Source-Code References

- `Assets/Scripts/FireExtinguisherInteraction.cs` (L222–518)
- `Assets/Scripts/ScenarioProgressionManager.cs` (L141–162)
- `voice-safety-trainer/voice_unity_bridge.py` (L114–154, L198–266)

---

## 4. Related Documents

- [Complete Project Working](./complete-project-working.md)
- [Feature-Wise Working](./feature-wise-working.md)
- [UDP Protocol and Message Lifecycle](./udp-protocol-and-message-lifecycle.md)
