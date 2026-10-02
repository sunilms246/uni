using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using WeldingTraining;

namespace WeldingTraining.EditorTools
{
    /// <summary>
    /// Creates and wires the fire emergency scenario (FireEmergency, EmergencyButton,
    /// EmergencyRedLight) into the existing welding workspace.
    ///
    /// Design rules this builder follows:
    ///   - Reuses the EXISTING gas cylinders and the EXISTING FireExtinguisher. It never moves,
    ///     rebuilds or deletes them.
    ///   - Idempotent: every object is looked up by name first and only created when missing,
    ///     so repeated builds never produce duplicates.
    ///   - Idempotent part-system wiring: particle modules are configured on the existing
    ///     ParticleSystem, so re-running only refreshes settings.
    /// </summary>
    public static class FireEmergencyBuilder
    {
        const string RoomRoot = "WeldingTrainingRoom";
        const string FireRootName = "FireEmergency";
        const string ButtonRootName = "EmergencyButton";
        const string RedLightRootName = "EmergencyRedLight";

        static readonly Color FlameCore = new Color(1f, 0.86f, 0.42f);
        static readonly Color FlameMid = new Color(1f, 0.46f, 0.09f);
        static readonly Color FlameTip = new Color(0.72f, 0.10f, 0.02f);
        static readonly Color SmokeHot = new Color(0.22f, 0.20f, 0.19f);
        static readonly Color SmokeCool = new Color(0.07f, 0.07f, 0.08f);

        public static void Build()
        {
            Scene scene = SceneManager.GetActiveScene();
            Transform room = FindDeep(scene, RoomRoot);
            if (room == null)
            {
                Debug.LogWarning("[WeldingTraining] FireEmergencyBuilder: '" + RoomRoot +
                                 "' not found; skipping fire emergency build.");
                return;
            }

            // ---------------------------------------------------------------- locate existing assets
            Transform fireAnchor = ResolveFireAnchor(scene, room);
            Transform extinguisher = FindDeep(scene, "FireExtinguisher");
            if (extinguisher == null)
            {
                Debug.LogWarning("[WeldingTraining] FireEmergencyBuilder: existing FireExtinguisher not found; " +
                                 "button and beacon will be placed relative to the fire instead.");
            }

            // ---------------------------------------------------------------- fire effects
            // The whole FireEmergency root rides on the anchor, so the flames always sit in the
            // gap beside the cylinders no matter how the cylinders are laid out.
            Transform fireRoot = GetOrCreateChild(room, FireRootName);
            fireRoot.position = fireAnchor.position;
            fireRoot.rotation = Quaternion.identity;
            fireRoot.localScale = Vector3.one;

            var fire = GetOrCreateParticle(fireRoot, "FireEffect", 0.35f, ParticleCount(28, 14, 10));
            ConfigureFire(fire);
            fire.gameObject.SetActive(false);

            var smoke = GetOrCreateParticle(fireRoot, "SmokeEffect", 0f, ParticleCount(18, 9, 6));
            ConfigureSmoke(smoke);
            smoke.gameObject.SetActive(false);

            // FireLight: warm orange, flickers, off in the normal state.
            Light fireLight = GetOrCreateChildComponent<Light>(fireRoot, "FireLight", typeof(Light));
            Undo.RecordObject(fireLight, "Fire light");
            fireLight.type = LightType.Point;
            fireLight.color = new Color(1f, 0.55f, 0.20f);
            fireLight.intensity = 3.2f;      // deliberately modest, not a floodlight
            fireLight.range = 6.5f;
            fireLight.shadows = LightShadows.None;   // cheap, and 3 lights is plenty for a 1-flame fire
            fireLight.enabled = false;

            // ---------------------------------------------------------------- emergency button
            Transform buttonRoot = GetOrCreateChild(room, ButtonRootName);
            buttonRoot.position = ResolveButtonPosition(fireAnchor, extinguisher, room);
            // Face the button back into the room so the label and cap are actually readable
            // from where the worker stands.
            buttonRoot.rotation = Quaternion.LookRotation(FaceRoomDirection(buttonRoot.position, room), Vector3.up);
            BuildButtonBody(buttonRoot);

            // ---------------------------------------------------------------- red beacon
            Transform redRoot = GetOrCreateChild(room, RedLightRootName);
            redRoot.position = extinguisher != null
                ? extinguisher.position + new Vector3(0f, 0.42f, 0.06f)
                : fireAnchor.position + new Vector3(0f, 1.5f, 0f);
            redRoot.rotation = Quaternion.LookRotation(FaceRoomDirection(redRoot.position, room), Vector3.up);
            BuildRedBeacon(redRoot);

            // ---------------------------------------------------------------- system
            Transform sysRoot = GetOrCreateChild(room, "FireEmergency_System");
            if (sysRoot.GetComponent<FireEmergencySystem>() == null)
                Undo.AddComponent(sysRoot.gameObject, typeof(FireEmergencySystem));

            var system = sysRoot.GetComponent<FireEmergencySystem>();
            Undo.RecordObject(system, "Wire fire emergency system");

            Wire(system, "fireEffect", fire.gameObject);
            Wire(system, "smokeEffect", smoke.gameObject);
            Wire(system, "fireLight", fireLight);
            Wire(system, "emergencyRedLight", redRoot.GetComponent<Light>());
            // Must be the Lens specifically. GetComponentInChildren<Renderer>() would return the
            // Housing instead, which silently pulses the wrong object.
            Wire(system, "emergencyRedLens", redRoot.Find("Lens").GetComponent<Renderer>());
            Wire(system, "emergencyButton", buttonRoot.gameObject);
            Wire(system, "buttonCap", buttonRoot.Find("Cap"));
            Wire(system, "emergencyAlarm", buttonRoot.GetComponent<AudioSource>());

            system.CaptureButtonRest();
            system.CaptureLightBaselines();
            system.CaptureRedBase();

            // Normal state must be the default: nothing visible, nothing lit.
            system.ResetEmergency();

            EditorUtility.SetDirty(system);
            EditorSceneManager.MarkSceneDirty(scene);
        }

        // ================================================================ placement

        /// <summary>
        /// Picks the spot the fire burns at. Prefers a real gap between the existing cylinders
        /// so the flames read as coming from the gas bank, but never overlap a cylinder.
        /// </summary>
        static Transform ResolveFireAnchor(Scene scene, Transform room)
        {
            Transform argon = FindDeep(scene, "GasBottle_Argon");
            Transform co2 = FindDeep(scene, "GasBottle_CO2");
            Transform acetylene = FindDeep(scene, "GasBottle_Acetylene");

            if (argon != null && acetylene != null)
            {
                // Sit between Argon and CO2 - the natural gap in the row of three.
                var mid = (argon.position + co2.position) * 0.5f;
                var go = GetOrCreateChild(room, "FireAnchor");
                go.position = mid + new Vector3(0f, 0.10f, -0.55f);  // pull toward the worker, off the bottles
                return go;
            }

            var fallback = GetOrCreateChild(room, "FireAnchor");
            fallback.position = room.position + new Vector3(0f, 0f, 0f);
            return fallback;
        }

        /// <summary>Horizontal direction from a position back toward the middle of the room.</summary>
        static Vector3 FaceRoomDirection(Vector3 from, Transform room)
        {
            Vector3 toCentre = new Vector3(room.position.x, from.y, room.position.z) - from;
            toCentre.y = 0f;
            if (toCentre.sqrMagnitude < 0.0001f) return Vector3.forward;
            return toCentre.normalized;
        }

        static Vector3 ResolveButtonPosition(Transform fireAnchor, Transform extinguisher, Transform room)
        {
            // Requirement: button near the existing extinguisher.
            if (extinguisher != null)
            {
                // Stand it on the floor beside the extinguisher, facing into the room.
                Vector3 p = extinguisher.position;
                p.y = 1.05f;
                p.x += 0.34f;
                p.z += 0.06f;
                return p;
            }

            Vector3 q = fireAnchor.position;
            q.y = 1.05f;
            q.x += 0.9f;
            return q;
        }

        // ================================================================ button construction

        static void BuildButtonBody(Transform root)
        {
            // Reuse existing children so re-running does not stack duplicates.
            Transform back = GetOrCreateChild(root, "Backplate");
            SetBox(back, new Vector3(0.14f, 0.17f, 0.035f), "EmergencyButton_Body",
                new Color(0.16f, 0.17f, 0.19f), 0.1f, 0.4f);

            Transform bezel = GetOrCreateChild(root, "Bezel");
            SetBox(bezel, new Vector3(0.075f, 0.075f, 0.022f), "EmergencyButton_Bezel",
                new Color(0.72f, 0.70f, 0.06f), 0.25f, 0.6f);
            bezel.localPosition = new Vector3(0f, 0.018f, 0.022f);

            Transform cap = GetOrCreateChild(root, "Cap");
            SetCylinder(cap, new Vector3(0.052f, 0.026f, 0.052f), "EmergencyButton_Cap",
                new Color(0.78f, 0.06f, 0.05f), 0.05f, 0.55f);
            cap.localPosition = new Vector3(0f, 0.018f, 0.036f);

            // Label so it reads as an emergency control. TextMesh is cheap and needs no assets.
            Transform label = GetOrCreateChild(root, "Label");
            if (label.GetComponent<TextMesh>() == null) Undo.AddComponent(label.gameObject, typeof(TextMesh));
            var tm = label.GetComponent<TextMesh>();
            Undo.RecordObject(tm, "Label");
            tm.text = "EMERGENCY";
            tm.fontSize = 64;
            tm.characterSize = 0.0016f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = new Color(0.95f, 0.95f, 0.95f);
            label.localPosition = new Vector3(0f, -0.055f, 0.021f);
            // TextMesh faces +Z by default, which is already toward the player, so no flip.
            label.localRotation = Quaternion.identity;
            label.localScale = Vector3.one;

            // Interaction collider lives on the Cap, so a raycast/VR poke hits the moving part
            // and the backplate stays a plain solid object.
            if (cap.GetComponent<Collider>() == null)
                Undo.AddComponent(cap.gameObject, typeof(SphereCollider));
            var capCol = cap.GetComponent<SphereCollider>();
            Undo.RecordObject(capCol, "Button hit area");
            capCol.isTrigger = true;
            capCol.center = Vector3.zero;
            capCol.radius = 0.035f;

            // Pressable hit area + VR/click hook.
            if (root.GetComponent<EmergencyButtonPress>() == null)
                Undo.AddComponent(root.gameObject, typeof(EmergencyButtonPress));

            // Alarm slot. No AudioClip is assigned on purpose - the system works without one
            // and the inspector field is ready for the user to drop a clip in.
            if (root.GetComponent<AudioSource>() == null) Undo.AddComponent(root.gameObject, typeof(AudioSource));
            var audio = root.GetComponent<AudioSource>();
            Undo.RecordObject(audio, "Alarm slot");
            audio.playOnAwake = false;
            audio.loop = true;
            audio.spatialBlend = 1f;          // positional alarm in a VR space
            audio.rolloffMode = AudioRolloffMode.Linear;
            audio.minDistance = 2f;
            audio.maxDistance = 22f;
            audio.dopplerLevel = 0f;

            // No collider on the root: the Cap's trigger sphere is the interaction target so
            // pressing does not collide with the plate.
            var rootCol = root.GetComponent<Collider>();
            if (rootCol != null) Undo.DestroyObjectImmediate(rootCol);
        }

        // ================================================================ red beacon construction

        static void BuildRedBeacon(Transform root)
        {
            // Housing / back plate.
            Transform housing = GetOrCreateChild(root, "Housing");
            SetBox(housing, new Vector3(0.10f, 0.10f, 0.05f), "EmergencyBeacon_Housing",
                new Color(0.14f, 0.15f, 0.16f), 0.15f, 0.35f);
            housing.localPosition = new Vector3(0f, 0f, -0.03f);

            // Emissive lens - this is what the player actually sees flash.
            Transform lens = GetOrCreateChild(root, "Lens");
            SetSphere(lens, 0.055f, "EmergencyBeacon_Lens", new Color(0.35f, 0.03f, 0.03f));
            lens.localPosition = Vector3.zero;

            var lensMat = lens.GetComponent<MeshRenderer>().sharedMaterial;
            if (lensMat != null)
            {
                Undo.RecordObject(lensMat, "Lens emission");
                lensMat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                EditorUtility.SetDirty(lensMat);
            }

            // The red point light. Intensity is captured by the system as its pulse baseline.
            if (root.GetComponent<Light>() == null) Undo.AddComponent(root.gameObject, typeof(Light));
            var red = root.GetComponent<Light>();
            Undo.RecordObject(red, "Red emergency light");
            red.type = LightType.Point;
            red.color = new Color(1f, 0.07f, 0.05f);
            red.intensity = 4.5f;
            red.range = 7.5f;
            red.shadows = LightShadows.None;
            red.enabled = false;
        }

        // ================================================================ particle configuration

        /// <summary>Low particle budget: this is a single flame, not a bonfire.</summary>
        static int ParticleCount(int rate, int bursts, int maxAlive)
        {
            // maxAlive is used by the caller through ConfigureFire/ConfigureSmoke.
            return Mathf.Max(1, rate) + bursts + maxAlive;
        }

        static void ConfigureFire(ParticleSystem ps)
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.duration = 1f;
            main.loop = true;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.55f, 1.05f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.15f, 1.95f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.34f, 0.58f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.gravityModifier = 0.16f;      // flames rise; slight upward buoyancy
            main.maxParticles = 40;            // hard ceiling, keeps VR perf predictable
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 28f;       // ~28 particles/sec total budget
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 6) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 13f;
            shape.radius = 0.13f;
            shape.rotation = new Vector3(-90f, 0f, 0f);   // cone points up
            shape.alignToDirection = true;

            var color = ps.colorOverLifetime;
            color.enabled = true;
            // Bright core -> orange -> dark tip: reads as a real flame gradient.
            var grad = new Gradient();
            grad.SetKeys(
                new[]
                {
                    new GradientColorKey(Color.white, 0f),
                    new GradientColorKey(FlameMid, 0.45f),
                    new GradientColorKey(FlameTip, 1f)
                },
                new[]
                {
                    new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(0.85f, 0.55f),
                    new GradientAlphaKey(0f, 1f)
                });
            color.color = new ParticleSystem.MinMaxGradient(grad);

            var sizeOverLife = ps.sizeOverLifetime;
            sizeOverLife.enabled = true;
            sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, AnimateSize());

            var limitVel = ps.limitVelocityOverLifetime;
            limitVel.enabled = true;
            limitVel.dampen = 0.22f;           // gentle turbulence damping
            limitVel.limit = new ParticleSystem.MinMaxCurve(0.35f, 1.6f);

            // Three sine noise bands give irregular, non-repeating flicker.
            var noise = ps.noise;
            noise.enabled = true;
            noise.quality = ParticleSystemNoiseQuality.Medium;
            noise.strength = 0.32f;
            noise.frequency = 0.85f;
            noise.scrollSpeed = 0.55f;
            noise.damping = true;
            noise.octaveCount = 2;
            noise.octaveMultiplier = 1.9f;
            noise.octaveScale = 0.42f;
            noise.rotationAmount = 0.35f;   // slight flame twist so it is not a flat sheet

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.alignment = ParticleSystemRenderSpace.View;
            renderer.sortingFudge = -4f;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        static AnimationCurve AnimateSize()
        {
            // Flames are widest low down and taper off as they rise.
            var curve = new AnimationCurve();
            curve.AddKey(0f, 0.45f);
            curve.AddKey(0.35f, 1f);
            curve.AddKey(1f, 0.25f);
            return curve;
        }

        static void ConfigureSmoke(ParticleSystem ps)
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.duration = 2f;
            main.loop = true;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(2.4f, 4.2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.55f, 1.05f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.55f, 0.95f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.gravityModifier = -0.06f;     // warm smoke drifts upward
            main.maxParticles = 24;             // hard ceiling
            main.simulationSpace = ParticleSystemSimulationSpace.Local;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 9f;         // well under the fire's budget
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 4) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Hemisphere;
            shape.radius = 0.28f;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            shape.alignToDirection = true;

            var color = ps.colorOverLifetime;
            color.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[]
                {
                    new GradientColorKey(SmokeHot, 0f),
                    new GradientColorKey(SmokeCool, 1f)
                },
                new[]
                {
                    new GradientAlphaKey(0f, 0f),
                    new GradientAlphaKey(0.55f, 0.25f),   // fades in
                    new GradientAlphaKey(0.35f, 0.7f),    // dissipates
                    new GradientAlphaKey(0f, 1f)          // fully gone
                });
            color.color = new ParticleSystem.MinMaxGradient(grad);

            var sizeOverLife = ps.sizeOverLifetime;
            sizeOverLife.enabled = true;
            sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, AnimateSmokeSize());

            var noise = ps.noise;
            noise.enabled = true;
            noise.quality = ParticleSystemNoiseQuality.Medium;
            noise.strength = 0.22f;
            noise.frequency = 0.35f;
            noise.scrollSpeed = 0.18f;
            noise.damping = true;
            noise.octaveCount = 2;

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.alignment = ParticleSystemRenderSpace.View;
            renderer.sortingFudge = -6f;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        static AnimationCurve AnimateSmokeSize()
        {
            var curve = new AnimationCurve();
            curve.AddKey(0f, 0.55f);
            curve.AddKey(1f, 2.1f);   // plume expands as it rises
            return curve;
        }

        // ================================================================ particle materials

        static Material GetOrCreateParticleMaterial(string name)
        {
            WeldingMatUtil.EnsureFolder();

            string path = WeldingMatUtil.MaterialRoot + "/" + name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit")
                             ?? Shader.Find("Particles/Standard Unlit")
                             ?? Shader.Find("Sprites/Default");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            return mat;
        }

        static ParticleSystem GetOrCreateParticle(Transform parent, string name, float yOffset, int seedBudget)
        {
            var existing = parent.Find(name);
            if (existing == null)
            {
                var go = new GameObject(name);
                Undo.RegisterCreatedObjectUndo(go, "Create " + name);
                Undo.SetTransformParent(go.transform, parent, "Parent " + name);
                go.transform.localPosition = new Vector3(0f, yOffset, 0f);
                existing = go.transform;
            }

            if (existing.GetComponent<ParticleSystem>() == null)
                Undo.AddComponent(existing.gameObject, typeof(ParticleSystem));

            var ps = existing.GetComponent<ParticleSystem>();
            Undo.RecordObject(ps, "Configure " + name);

            // Additive for flame, alpha-blended for smoke.
            bool fire = name.StartsWith("Fire");
            var mat = GetOrCreateParticleMaterial(fire ? "Fire_Particles" : "Smoke_Particles");
            Undo.RecordObject(mat, "Particle material");
            ApplyParticleMaterial(mat, fire);
            EditorUtility.SetDirty(mat);

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            Undo.RecordObject(renderer, "Particle renderer");
            renderer.sharedMaterial = mat;

            return ps;
        }

        static void ApplyParticleMaterial(Material mat, bool fire)
        {
            var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader != null && mat.shader != shader) mat.shader = shader;

            // URP particle blending lives in the surface mode + these tags.
            mat.SetFloat("_Surface", 1f);              // 0 opaque, 1 transparent
            mat.SetFloat("_Blend", fire ? 1f : 0f);    // 1 additive, 0 alpha
            mat.SetFloat("_ZWrite", 0f);
            mat.SetFloat("_Cull", 0f);                 // 0 off - double sided, looks better from inside
            mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", fire
                ? (float)UnityEngine.Rendering.BlendMode.One
                : (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.LessEqual);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;

            if (mat.HasProperty("_BaseColor"))
            {
                // HDR values + emission make the flame self-illuminating under URP.
                mat.SetColor("_BaseColor", fire
                    ? new Color(1.9f, 1.15f, 0.45f, 1f)
                    : new Color(0.55f, 0.53f, 0.51f, 1f));
            }

            if (mat.HasProperty("_EmissionColor"))
                mat.SetColor("_EmissionColor", fire
                    ? new Color(2.2f, 1.05f, 0.30f)
                    : new Color(0.05f, 0.04f, 0.04f));

            mat.globalIlluminationFlags = fire
                ? MaterialGlobalIlluminationFlags.RealtimeEmissive
                : MaterialGlobalIlluminationFlags.None;
        }

        // ================================================================ generic helpers

        static Transform FindDeep(Scene scene, string name)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                var t = FindDeep(root.transform, name);
                if (t != null) return t;
            }
            return null;
        }

        static Transform FindDeep(Transform t, string name)
        {
            if (t.name == name) return t;
            for (int i = 0; i < t.childCount; i++)
            {
                var r = FindDeep(t.GetChild(i), name);
                if (r != null) return r;
            }
            return null;
        }

        /// <summary>Returns the existing child with this name, or creates it exactly once.</summary>
        static Transform GetOrCreateChild(Transform parent, string name)
        {
            var existing = parent.Find(name);
            if (existing != null) return existing;

            var go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, "Create " + name);
            Undo.SetTransformParent(go.transform, parent, "Parent " + name);
            return go.transform;
        }

        static T GetOrCreateChildComponent<T>(Transform parent, string name, Type componentType)
            where T : Component
        {
            var t = GetOrCreateChild(parent, name);
            if (t.GetComponent(componentType) == null) Undo.AddComponent(t.gameObject, componentType);
            return t.GetComponent<T>();
        }

        static Light GetOrCreateChildLight(Transform parent, string name)
        {
            var t = GetOrCreateChild(parent, name);
            if (t.GetComponent<Light>() == null) Undo.AddComponent(t.gameObject, typeof(Light));
            return t.GetComponent<Light>();
        }

        static void SetBox(Transform t, Vector3 size, string matName, Color color, float metallic, float smoothness)
        {
            t.localPosition = Vector3.zero;
            t.localRotation = Quaternion.identity;
            t.localScale = Vector3.one;

            if (t.GetComponent<MeshFilter>() == null) Undo.AddComponent(t.gameObject, typeof(MeshFilter));
            if (t.GetComponent<MeshRenderer>() == null) Undo.AddComponent(t.gameObject, typeof(MeshRenderer));

            var filter = t.GetComponent<MeshFilter>();
            Undo.RecordObject(filter, "Box mesh");
            filter.sharedMesh = FindBuiltinMesh(PrimitiveType.Cube);
            t.localScale = size;

            ApplyLit(t.GetComponent<MeshRenderer>(), matName, color, metallic, smoothness);
        }

        static void SetCylinder(Transform t, Vector3 size, string matName, Color color, float metallic, float smoothness)
        {
            t.localRotation = Quaternion.Euler(90f, 0f, 0f); // cylinder's axis is +Y, face it out along +Z
            t.localScale = Vector3.one;

            if (t.GetComponent<MeshFilter>() == null) Undo.AddComponent(t.gameObject, typeof(MeshFilter));
            if (t.GetComponent<MeshRenderer>() == null) Undo.AddComponent(t.gameObject, typeof(MeshRenderer));

            var cyl = FindBuiltinMesh(PrimitiveType.Cylinder);
            var filter = t.GetComponent<MeshFilter>();
            Undo.RecordObject(filter, "Cylinder mesh");
            filter.sharedMesh = cyl;
            t.localScale = size;

            ApplyLit(t.GetComponent<MeshRenderer>(), matName, color, metallic, smoothness);
        }

        static void SetSphere(Transform t, float diameter, string matName, Color color)
        {
            t.localPosition = Vector3.zero;
            t.localRotation = Quaternion.identity;
            t.localScale = Vector3.one;

            if (t.GetComponent<MeshFilter>() == null) Undo.AddComponent(t.gameObject, typeof(MeshFilter));
            if (t.GetComponent<MeshRenderer>() == null) Undo.AddComponent(t.gameObject, typeof(MeshRenderer));

            var sph = FindBuiltinMesh(PrimitiveType.Sphere);
            var filter = t.GetComponent<MeshFilter>();
            Undo.RecordObject(filter, "Sphere mesh");
            filter.sharedMesh = sph;
            t.localScale = Vector3.one * diameter;

            ApplyLit(t.GetComponent<MeshRenderer>(), matName, color, 0f, 0.75f);
        }

        static Mesh FindBuiltinMesh(PrimitiveType type)
        {
            // Built-in primitive meshes are not loadable from Resources by name, so use a
            // throwaway primitive and steal its shared mesh. No Collider is added by CreatePrimitive
            // removal here because the whole temp object is destroyed immediately.
            var temp = GameObject.CreatePrimitive(type);
            var mesh = temp.GetComponent<MeshFilter>().sharedMesh;
            UnityEngine.Object.DestroyImmediate(temp);
            return mesh;
        }

        static void ApplyLit(MeshRenderer mr, string matName, Color color, float metallic, float smoothness)
        {
            var mat = WeldingMatUtil.GetOrCreate(matName, color, metallic, smoothness);
            Undo.RecordObject(mr, "Assign material");
            mr.sharedMaterial = mat;

            // Emergency hardware should not cast heavy shadows in a VR scene.
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        /// <summary>
        /// Assigns a private [SerializeField] through SerializedObject so it behaves exactly like
        /// an Inspector drag-and-drop, without needing the field to be public.
        /// </summary>
        static void Wire(FireEmergencySystem system, string fieldName, UnityEngine.Object value)
        {
            var so = new SerializedObject(system);
            var prop = so.FindProperty(fieldName);
            if (prop == null)
            {
                Debug.LogWarning("[WeldingTraining] FireEmergencyBuilder: no field '" + fieldName +
                                 "' on FireEmergencySystem.");
                return;
            }

            prop.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
