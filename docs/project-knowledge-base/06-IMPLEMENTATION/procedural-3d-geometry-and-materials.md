# Procedural 3D Geometry and Materials

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document how `Mynew` constructs 3D equipment assemblies, swept Catmull-Rom hoses/chains, and URP materials via C# code.

---

## 1. Procedural Swept-Tube Geometry (`TubeMeshFactory.cs` & `HoseRig.cs`)

`TubeMeshFactory` provides reusable static spline and tube mesh generation used in **three places**:
1. **Dynamic Gas Cylinder Hoses (`HoseRig.cs` + `GasCylinderBuilder.cs`):** Connects `Hose_Outlet` on Argon, CO2, and Acetylene bottles to `Torch_Hose_Inlet` (or `DetachedHoseNozzle` during Scenario 2).
2. **Static Safety Chains (`GasCylinderBuilder.BuildChain`):** Generates 3 circular swept chains around the cylinders (`Chain_-3.50`, `Chain_-2.90`, `Chain_-2.30`) at `ChainY = 1.05 m`, `ChainRadius = 0.145 m`.
3. **Static Fire Extinguisher Hose (`FireExtinguisherBuilder.BuildHose`):** Sweeps a 7-control-point Catmull-Rom curve (`radius = 0.013 m`, `8` radial segments) and saves the mesh asset to `Assets/Meshes/WeldingTraining/FireExtinguisher_Hose.asset`.

---

## 2. Procedural Primitive Assemblies (`Assets/Editor/WeldingTraining/`)

Instead of importing external `.fbx` models for industrial hardware, Editor builders assemble detailed hierarchies from Unity primitives (`Cube`, `Cylinder`, `Sphere`, `Capsule`) plus `TextMesh` labels:

| Builder | Constructed Assembly | Part Count / Highlights |
|---|---|---|
| `GasCylinderBuilder.cs` | `GasBottle_Argon`, `GasBottle_CO2`, `GasBottle_Acetylene`, `GasCylinders_Safety`, `GasCylinders_Hoses` | 16 child parts per bottle (`Foot_Ring`, `Body`, `Shoulder`, `Shoulder_Band`, `Neck`, `Valve_Block`, `Valve_Bonnet`, `Handwheel_Stem`, `Handwheel`, `Regulator_Body`, dual gauges, `Outlet_Barb`, `Hose_Collar`, `Hose_Outlet`) + `Safety_Rail` + 2 posts + 3 chains + 3 `HoseRig`s. |
| `FireExtinguisherBuilder.cs` | `FireExtinguisher` | `Tank` (Capsule `0.17x0.52 m`), `FootRing`, `NeckCollar`, `ValveBlock`, `HandleGrip`, `HandleLever`, `SafetyPin`, `Gauge`, `GaugeNeedle`, `Hose`, `HoseCollar`, `Nozzle`. Auto-seats against nearest room wall using renderer bounds. |
| `FireEmergencyBuilder.cs` | `FireEmergency`, `EmergencyButton`, `EmergencyRedLight`, `FireEmergency_System` | `FireEffect`, `SmokeEffect`, `FireLight`, `Backplate`, `Bezel`, pressable `Cap` (`SphereCollider` trigger), `"EMERGENCY"` `TextMesh`, `Housing`, emissive `Lens`, red `Light`. |
| `ElectricMCBBoxBuilder.cs` | `ElectricMCBBox` | `Cabinet` (5 walls + 2 flanges + `"MAIN DISTRIBUTION - 415V"` badge), open `DoorHinge` (`-72°` Y) with `"DANGER 415V 3-PHASE..."` plate, `Conduits` (top/bottom pipes + couplers), `Interior` (`InsulationBoard`, 2 DIN rails, `Main_Isolator_3Phase`, 6 `MCB_Switch_*` with #5 tripped, `Aux_Contactor`, busbars, `CharredFaultSpot`), `Indicators` (`LED_Power`, `LED_Fault`), `FaultSparkPoint` (particles + `SparkLight`), `MainsHumAudio`. |

---

## 3. URP Material Management (`WeldingMatUtil.cs` & Particle Materials)

- **`WeldingMatUtil.GetOrCreate(name, color, metallic, smoothness)`** (`Assets/Editor/WeldingTraining/WeldingMatUtil.cs`):
  - Stores all generated `.mat` assets in `Assets/Materials/WeldingTraining/` (38 materials exist on disk).
  - Resolves shader in priority order: `"Universal Render Pipeline/Lit"` → `"Universal Render Pipeline/Simple Lit"` → `"Standard"` → `"Diffuse"`.
  - Writes `_BaseColor`, `_Color`, `_Metallic`, `_Smoothness`, `_Glossiness`.
- **URP Particle Materials (`FireEmergencyBuilder.ApplyParticleMaterial`):**
  - Uses `"Universal Render Pipeline/Particles/Unlit"`, `_Surface = 1` (Transparent), `_ZWrite = 0`, `_Cull = 0` (double-sided).
  - `Fire_Particles.mat`: Additive (`_Blend = 1`, `DstBlend = One`), HDR `_BaseColor (1.9, 1.15, 0.45)` + `_EmissionColor (2.2, 1.05, 0.30)`.
  - `Smoke_Particles.mat`: Alpha-blended (`_Blend = 0`, `DstBlend = OneMinusSrcAlpha`).

---

## 4. Related Documents

- [Procedural Audio and Mesh Algorithms](../07-ALGORITHMS-AND-AI/procedural-audio-and-mesh-algorithms.md)
- [Editor Automation and Scene Builders](./editor-automation-and-scene-builders.md)
- [Scene and Asset Schema](../05-DATABASE-AND-APIS/scene-and-asset-schema.md)
