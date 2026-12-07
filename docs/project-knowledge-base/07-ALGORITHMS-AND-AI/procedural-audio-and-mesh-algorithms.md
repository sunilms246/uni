# Procedural Audio and Mesh Algorithms

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document every procedural DSP audio synthesis routine and spline/mesh generation algorithm in `Mynew`.

---

## 1. Procedural Audio Synthesis Inventory

Four files synthesize WAV/AudioClip waveforms mathematically without external sound-design binaries:

### 1.1 Emergency Evacuation Alarm (`Assets/Audio/make_alarm.py`)
- **Output:** `Assets/Audio/emergency_alarm.wav` (`44100 Hz`, `16-bit` mono PCM, `4.0 s` seamless loop).
- **Algorithm:** Alternates `HIGH_HZ = 880.0 Hz` and `LOW_HZ = 620.0 Hz` every `TONE_SECONDS = 0.35 s`, resetting phase at slot transitions with `8 ms` linear attack/release ramps and adding a `0.18 * sin(6πft)` 3rd harmonic for buzzer timbre.

### 1.2 Fire Extinguisher Hiss (`FireExtinguisherInteraction.GenerateExtinguisherHissClip`, L721–742)
- **Specs:** `22050 Hz`, `1.0 s`, mono `AudioClip` (`seed = 1337`).
- **Algorithm:** Single-pole IIR low-pass filter on uniform white noise: `prev = prev * 0.45f + white * 0.55f`, scaled by `0.4f`.

### 1.3 High-Pressure Gas Leak Hiss (`GasLeakScenario.GenerateHighPressureHissClip`, L306–328)
- **Specs:** `44100 Hz`, `1.0 s`, mono `AudioClip` (`seed = 4567`), `spatialBlend = 1.0f`.
- **Algorithm:** Higher-bandwidth low-pass noise (`prev = prev * 0.35f + white * 0.65f`) mixed with amplitude-modulated `3200 Hz` air-shear tone: `prev * 0.7f + sin(2π * 3200 * t) * rand * 0.25f`.

### 1.4 MCB Electrical Fault & Breaker Audio (`ElectricMCBBox.cs`, L585–723)
| Clip | Duration / Rate | Synthesis Formula |
|---|---|---|
| `SparkSnap` | `0.18 s` @ `44.1 kHz` | Exponential noise decay (`exp(-36t)`) + `1800 Hz` damped ring (`exp(-70t) * 0.45`) |
| `SparkArc` | `0.32 s` @ `44.1 kHz` | Half-sine envelope × (white noise `0.6` + `100 Hz`/`250 Hz` mains buzz `0.4` + random micro-zaps `p=0.12`) |
| `HeavyZap` | `0.42 s` @ `44.1 kHz` | `65 Hz` boom (`exp(-12t)`) + hiss (`exp(-18t)`) scaled by `exp(-22t)` + sparse micro-crackles (`t in [0.05, 0.28]`) |
| `MainsHumLoop` | `1.0 s` @ `22.05 kHz` | Additive 50 Hz mains harmonics: `0.55*sin(50Hz) + 0.30*sin(100Hz) + 0.15*sin(150Hz)` × `0.5` |
| `BreakerTrip` / `BreakerReset` | `0.16 s` @ `44.1 kHz` | Mechanical thud (`110 Hz` trip / `160 Hz` reset, `exp(-26t)`) + noise click (`exp(-42t)`) |

---

## 2. Catmull-Rom Spline & Parallel-Transport Tube Mesh (`TubeMeshFactory.cs` & `HoseRig.cs`)

```mermaid
flowchart LR
    Endpoints["World Endpoints (start, end)"] --> Smooth["Exponential Smoothing\n1 - exp(-followSharpness * dt)"]
    Smooth --> Gate{"Rate <= 30 Hz AND\ndrift >= 0.005 m?"}
    Gate -->|No| Skip["Skip Rebuild"]
    Gate -->|Yes| Sag["Generate N Control Points\np.y -= droop * sin(pi * t)"]
    Sag --> Catmull["TubeMeshFactory.Resample()\nCatmull-Rom Spline"]
    Catmull --> Frames["Parallel-Transport Normal Frame\nQuaternion.FromToRotation(t[i-1], t[i])"]
    Frames --> Mesh["Write vertices, normals, uv, triangles\nIndexFormat UInt16 / UInt32"]
```

- **Droop Scaling (`HoseRig.cs` L143):** `droop = slack * Mathf.Clamp(distance / 0.8f, 0.25f, 1.6f)`.
- **Twist-Free Ring Frames (`TubeMeshFactory.cs` L75–86):** Propagates initial perpendicular vector `normal` along tangent chain via `Quaternion.FromToRotation(tangents[i - 1], tangents[i])` and re-projects onto `tangents[i]` to prevent Frenet-Serret twist flips.

---

## 3. Related Documents

- [Algorithms and Business Logic](./algorithms-and-business-logic.md)
- [Procedural 3D Geometry and Materials](../06-IMPLEMENTATION/procedural-3d-geometry-and-materials.md)
