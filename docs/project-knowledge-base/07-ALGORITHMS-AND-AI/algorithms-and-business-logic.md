# Algorithms and Business Logic

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document all core gameplay, physics, timing, smoothing, and safety-logic algorithms implemented in `Assets/Scripts/`.

---

## 1. Fire Suppression & Recovery Math (`FireExtinguisherInteraction.cs`)

- **Cone & Distance Check (`UpdateSpraying`, L376–385):**
  - Measures `toFire = fireAnchor.position - aimOrigin`.
  - `distToFire = toFire.magnitude <= Mathf.Max(12f, maxExtinguishDistance)`.
  - `angleToFire = Vector3.Angle(aimDir, toFire) <= Mathf.Max(65f, maxExtinguishAngle)`.
- **Integration & Completion:**
  - While aiming & spraying: `_extinguishProgress += Time.deltaTime / Mathf.Max(0.5f, extinguishDuration)` (`2.2 s` in `SampleScene.unity`).
  - Remaining strength: `remaining = Mathf.Clamp01(1f - _extinguishProgress)`. Scales `FireEffect` & `SmokeEffect` by `Mathf.Max(0.05f, remaining)` and `FireLight.intensity` by `_fireLightOriginalIntensity * remaining`.
  - Extinguish triggers at `_extinguishProgress >= 0.88f` (~`1.936 s` at `duration = 2.2`).
- **Recovery (`UpdateFireRecovery`, L399–407):**
  - When trigger is released early, `_extinguishProgress = Mathf.Max(0f, _extinguishProgress - Time.deltaTime * 0.35f)`.

---

## 2. Fire Flicker & Beacon Pulse (`FireEmergencySystem.cs`)

- **Dual-Source Fire Flicker (`Update`, L140–145):**
  - `t = Time.time * flickerSpeed` (`11f`).
  - `n = Mathf.PerlinNoise(t, 0f) * 0.6f + Mathf.Sin(t * 1.7f) * 0.4f`.
  - `scale = 1f + (n - 0.5f) * 2f * flickerAmount` (`0.18f`).
  - Modulates `fireLightBaseIntensity * scale` without compounding across frames.
- **Beacon Coroutine (`FlashBeaconRoutine`, L412–424):**
  - `period = 1f / Mathf.Max(0.01f, flashesPerSecond)` (`1.0 s`).
  - Lit for `period * flashDutyCycle` (`0.45 s`), dark for `period * (1 - 0.45)` (`0.55 s`).

---

## 3. Head-Before-Body Look & Exponential Smoothing (`WorkerController.cs`)

- **Frame-Rate Independent Smoothing:** `ExpSmoothing(rate) = 1f - Mathf.Exp(-rate * Time.deltaTime)`.
- **Head-Yaw Deadzone (`ReadLook`, L157–174):**
  - Computes signed `delta = Mathf.DeltaAngle(bodyYaw, Mathf.Repeat(_yaw, 360f))`.
  - If `|delta| > maxHeadYaw` (`35°`), clamps `headYaw` to `[-35°, +35°]` and shifts `bodyYaw = _yaw - headYaw`; smoothly rotates body toward `bodyYaw` at `bodyTurnSpeed = 12f`, applying `(_pitch, headYaw, 0)` locally to `HeadPivot`.

---

## 4. Torch Surface Raycast & Bounds Clamping (`TorchPickup.cs`)

- `PlaceInFrontOfPlayerOnTable()` (L341–437):
  1. Casts `Physics.RaycastAll` along camera ray up to `2.4 m` (`QueryTriggerInteraction.Ignore`).
  2. Filters hits by upward normal (`hit.normal.y >= 0.65f`) and ancestor named `"WeldBench_Top"` or `"WeldingMachine"`.
  3. Falls back to XZ bounding-box check at `playerTransform.position + forward * 0.85f` if ray misses.
  4. Clamps drop point `(x, z)` inside `[surfaceBounds.min + margin, surfaceBounds.max - margin]` using torch renderer extents (`halfWidth`, `halfDepth`), then calls `Physics.SyncTransforms()` and lifts Y if `bodyBounds.min.y < topY + 0.005f`.

---

## 5. Electrical Arc Scheduling & Fault LED Jitter (`ElectricMCBBox.cs`)

- Schedules next arc at `Random.Range(minInterval, maxInterval)` (`2.2 s` to `5.8 s`).
- Selects uniformly (`Random.Range(0, 3)`) among:
  - `0`: Single snap (`8–13` sparks, `0.06 s` flash at `0.8x` intensity)
  - `1`: Multi-strike sputtering arc (`2–3` pops of `10–17` sparks, `0.04–0.08 s` flashes)
  - `2`: Heavy discharge (`20–34` sparks + `3–5` smoke particles, `0.14 s` flash at `1.25x` intensity)
- `UpdateFaultLed()` pulses red emission via `0.4f + Mathf.PingPong(Time.time * 2.8f, 0.6f)` with a `3%` per-frame `0.2x` flicker dip.

---

## 6. Related Documents

- [Procedural Audio and Mesh Algorithms](./procedural-audio-and-mesh-algorithms.md)
- [Validation and Safety Rules](../05-DATABASE-AND-APIS/validation-and-safety-rules.md)
