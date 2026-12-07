# Module-Wise Working

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Explain the internal working mechanics of every major runtime and Python module in `Mynew`.

---

## 1. `ScenarioProgressionManager` (`Assets/Scripts/ScenarioProgressionManager.cs`)
- **Role:** Master drill coordinator & top-left objective HUD builder.
- **Internal Mechanism:**
  - Auto-instantiates itself on `WeldingTrainingRoom` via `[RuntimeInitializeOnLoadMethod(AfterSceneLoad)]` if missing.
  - Creates `TopLeftObjectivesPanel` inside `MovieSubtitleCanvas` (falling back to `FireAlarmPromptCanvas` or creating `ScenarioObjectivesCanvas` at sortingOrder `95`).
  - Uses `Mathf.PingPong(Time.time * 2.2f, 0.3f)` every `Update()` to modulate the alpha hex of the active drill's `▶` icon (`UpdateObjectiveUI(pulseHex)`).
  - Enforces one-way completion guards (`if (fireOutbreakState != DrillState.InProgress) return;`), schedules transitions via `_progressionRoutine` coroutines (`delayBetweenDrills = 4.0f`), and delegates Voice AI speech via `BroadcastVoiceAndCaption()`.

## 2. `FireEmergencySystem` (`Assets/Scripts/FireEmergencySystem.cs`)
- **Role:** Visual, lighting, and acoustic controller for fire emergencies.
- **Internal Mechanism:**
  - Resolves light intensity baselines safely in `Awake()` (`defaultFireLightIntensity = 3.2f`, `defaultRedLightIntensity = 4.5f`) to guard against `0` persistence bugs.
  - `Update()` applies Perlin + Sine flicker (`PerlinNoise * 0.6f + Sin(t * 1.7f) * 0.4f`) to `fireLight.intensity`.
  - `FlashBeaconRoutine()` alternates `emergencyRedLight` and `emergencyRedLens` (`_EMISSION` keyword + `_EmissionColor = lensLitColor * 3f`) at `1.0 Hz` with `45%` duty cycle.
  - `SetButtonPressed()` moves `buttonCap.localPosition.y` by `-buttonPressDepth` (`0.012f`) from `buttonRestY`.

## 3. `FireExtinguisherInteraction` (`Assets/Scripts/FireExtinguisherInteraction.cs`)
- **Role:** Interactive extinguisher pickup, spray simulation, and fire suppression.
- **Internal Mechanism:**
  - Caches initial wall mount transform (`_homePosition`, `_homeRotation`, `_homeParent`, `_homeScale`).
  - `Pickup()` auto-drops `TorchPickup` if held, parents extinguisher to `HeadPivot`, disables collider, and dynamically builds `SprayOrigin` `ParticleSystem` + `GenerateExtinguisherHissClip()` if unassigned.
  - `UpdateSpraying()` integrates `_extinguishProgress` when within distance/angle cone and scales down `FireEffect`/`SmokeEffect` + `FireLight`; `UpdateFireRecovery()` decays progress by `0.35/s` if spray stops early.
  - `PutDown()` snaps back to wall bracket if worker is within `3.2 m` of `_homePosition`, else drops upright `0.85 m` in front of worker.

## 4. `GasLeakScenario` (`Assets/Scripts/GasLeakScenario.cs`)
- **Role:** Pressurized acetylene hose detachment and cylinder valve isolation.
- **Internal Mechanism:**
  - Lazily constructs `DetachedHoseNozzle` (brass cylinder mesh + `WhitePressurizedGasJet` particle system + `44.1 kHz` procedural high-pressure hiss `AudioSource`).
  - On `TriggerGasLeak()`, positions nozzle `0.55 m` in front of worker at floor height (`floorY + 0.05f`), tilted `-25°` upward, and rewires `GasBottle_Acetylene_Hose`'s `HoseRig.end` from `Torch_Hose_Inlet` to `DetachedHoseNozzle`.
  - On `ShutOffGasValves()` (`E` within `2.4 m` of `GasBottleRack`), rotates `GasBottle_Acetylene/Handwheel` by `90°` Y, stops particles/hiss, and notifies `ScenarioProgressionManager`.

## 5. `ElectricMCBBox` (`Assets/Scripts/ElectricMCBBox.cs`)
- **Role:** 415V MCB fault arc simulation and breaker isolation.
- **Internal Mechanism:**
  - Synthesizes 5 procedural `AudioClip`s in `Awake()`: `SparkSnap` (`0.18 s`), `SparkArc` (`0.32 s`), `HeavyZap` (`0.42 s`), `MainsHumLoop` (`1.0 s`, 50/100/150 Hz harmonics), and `BreakerTrip`/`BreakerReset` (`0.16 s`).
  - While `_hazardActive && !_isIsolated`, counts down `_nextSparkTimer` (`2.2–5.8 s`) and runs `SparkRoutine()` with 3 random event profiles + stochastic `FlashLight()` flicker + `hazardRange` (`1.1 m`) arc warning.
  - `UpdateFaultLed()` pulses red `_EmissionColor` when energized, or switches to steady green (`LedSafeColor`) when `_isIsolated == true`.

## 6. `WorkerController`, `TorchPickup`, `HoseRig`, `VoiceHUDController`
- **`WorkerController`:** `CharacterController`-based movement (`2.4 / 4.6 m/s`), mouse/gamepad look with `35°` `maxHeadYaw` head-before-body turn, and damped `Animator.SetFloat("Speed")`.
- **`TorchPickup`:** Right-hand attachment (`mixamorig:RightHand`), `fireAlarmPriority` check yielding `F` key to `EmergencyButtonPress`, and raycast + bounds-clamped placement onto `WeldBench_Top` or `WeldingMachine`.
- **`HoseRig`:** Smoothed dynamic tube mesh generator connecting cylinder outlets to `Torch_Hose_Inlet` (or `DetachedHoseNozzle` during Scenario 2).
- **`VoiceHUDController`:** Background `UdpClient` receiver thread → `ConcurrentQueue<string>` → main-thread `JsonUtility` dispatch → timed `PlayerSubtitleText` (`5.0 s`) and `SystemSubtitleText` (`7.5 s`).

---

## 7. Related Documents

- [Architecture Components](../03-SYSTEM-ARCHITECTURE/architecture-components.md)
- [Feature-Wise Working](./feature-wise-working.md)
- [Procedural Audio and Mesh Algorithms](../07-ALGORITHMS-AND-AI/procedural-audio-and-mesh-algorithms.md)
