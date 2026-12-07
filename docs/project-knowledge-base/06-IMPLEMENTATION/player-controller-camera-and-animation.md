# Player Controller, Camera and Animation

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Explain the first-person worker locomotion system, head/body yaw decoupling, camera setup, Mixamo rig normalization, and Animator state machine.

---

## 1. Worker Hierarchy & Components

In `SampleScene.unity`, the player entity `Worker` at `(0.5, 0, -2.14)` has:
- `CharacterController`
- `WorkerController` (global namespace)
- `TorchPickup` (`WeldingTraining` namespace)
- Disabled legacy primitive parts (`Torso`, `Arm_L/R`, `Glove_L/R`, `Leg_L/R`, `Boot_L/R`, `Apron`)
- `HeadPivot` at `(0, 1.66, 0)` → parent of `Main Camera` (`nearClipPlane = 0.02`, `WorkerFollowCamera` disabled)
- `Worker_XBot` (instantiated from `Assets/Characters/X Bot.fbx`, normalized to `1.8 m` height) with `Animator` (`PlayerAnimator.controller`, `applyRootMotion = false`, `cullingMode = AlwaysAnimate`) and `WorkerProceduralWalk`

---

## 2. `WorkerController` Mechanics (`Assets/Scripts/WorkerController.cs`)

### 2.1 Movement & Gravity
- Walk speed: `2.4 m/s`; Run speed (`Left Shift` / Gamepad L3): `4.6 m/s`; Acceleration: `16 m/s²`.
- Smooth horizontal velocity via `Vector3.MoveTowards(_horizontal, wish * speed, acceleration * Time.deltaTime)` (snapped to zero below `1e-4`).
- Vertical velocity: grounded hold `-2f`; jump (`Space` / Gamepad South) sets `vy = Mathf.Sqrt(jumpHeight * -2f * gravity)` (`jumpHeight = 1.1`, `gravity = -18`).
- Calls `_controller.Move((_horizontal + _vertical) * Time.deltaTime)`.

### 2.2 Head-Before-Body Look Decoupling (`ReadLook()`, L134–175)
- Reads `Mouse.current.delta * 2.2f` + `Gamepad.current.rightStick * 140f * dt`.
- Clamps `_pitch` to `[-75°, +75°]`.
- Allows head yaw up to `maxHeadYaw = 35°` before turning body yaw smoothly via `ExpSmoothing(bodyTurnSpeed = 12f)`.
- Applies `_pitch` and `headYaw` to `headPivot.localRotation` and `bodyYaw` to `transform.rotation`.

### 2.3 Animation Driving (`PushSpeedToAnimator()`, L121–125)
- Validates float parameter `"Speed"` in `CacheAnimator()` and drives `animator.SetFloat(_speedHash, _horizontal.magnitude, 0.1f, Time.deltaTime)`.

---

## 3. Animator State Machine (`PlayerAnimatorBuilder.cs` & `PlayerAnimator.controller`)

```mermaid
stateDiagram-v2
    [*] --> Idle
    Idle --> Walk: "Speed > 0.1 (0.12s)"
    Walk --> Idle: "Speed < 0.1 (0.12s)"
    Walk --> Run: "Speed > 3.5 (0.12s)"
    Run --> Walk: "Speed < 3.5 (0.12s)"
```

- **Bound Mixamo Clips (`Assets/Characters/Animations/`):**
  - `Idle` ← `Unarmed Idle.fbx`
  - `Walk` ← `Walking.fbx`
  - `Run` ← `Running.fbx`
- `MixamoAnimationImporter` configures all FBX files as `Human` copying Avatar from `X Bot.fbx`, sets `loopTime = true`, disables root bake locks, and renames single clips to match filename.

---

## 4. Camera Modes & Procedural Walk Fallback

- **Active First-Person Mode (`FirstPersonCameraSetup.cs`):** `Main Camera` sits inside `HeadPivot` at eye height `1.66 m` with `nearClipPlane = 0.02`. Backface culling (`"Cull Back"`) prevents interior head geometry from occluding the camera view.
- **Disabled Third-Person Chase Mode (`WorkerFollowCamera.cs`):** Orbits `targetOffset = (0, 1.5, 0)` at `distance = 3.4 m` with `SphereCast` (`radius = 0.25`, `padding = 0.12`) collision pull-in and `SmoothDamp`. Can be restored via `Tools > Welding Training > Restore Third-Person Camera`.
- **Procedural Walk Fallback (`WorkerProceduralWalk.cs`):** Automatically disables itself in `Awake()` when `animator.runtimeAnimatorController.animationClips.Length > 0`. *(Note: contains a known copy-paste bug in `ApplyLeg()` line 223 using `_restLeftUpper` for both legs if ever active without clips.)*

---

## 5. Related Documents

- [Editor Automation and Scene Builders](./editor-automation-and-scene-builders.md)
- [Input Bindings and Controls](../05-DATABASE-AND-APIS/input-bindings-and-controls.md)
- [Known Issues and Technical Debt](../11-MAINTENANCE-AND-OPERATIONS/known-issues-and-technical-debt.md)
