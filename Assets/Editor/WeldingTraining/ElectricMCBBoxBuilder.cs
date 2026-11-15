using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using WeldingTraining;

namespace WeldingTraining.EditorTools
{
    /// <summary>
    /// Builds and wires an industrial wall-mounted MCB (Miniature Circuit Breaker) distribution
    /// box with conduit pipes, breaker switches, high-voltage warning sign, and an active
    /// electrical fault spark/arc system with 3D audio.
    ///
    /// Placed on Wall_North_Right near the welding machine, facing directly into the room.
    /// Idempotent: re-running refreshes parts and settings without duplicating objects.
    ///
    /// Menu: Tools/Welding Training/Rebuild Electric MCB Box
    /// </summary>
    public static class ElectricMCBBoxBuilder
    {
        public const string Menu = "Tools/Welding Training/";

        const string RoomRoot = "WeldingTrainingRoom";
        const string McbRootName = "ElectricMCBBox";

        // Authored wall position: on Wall_North_Right at eye/shoulder level, facing -Z into room
        static readonly Vector3 DefaultPosition = new Vector3(4.55f, 1.68f, 3.94f);
        static readonly Quaternion DefaultRotation = Quaternion.Euler(0f, 180f, 0f);

        // Industrial color palette
        static readonly Color CabinetGrey = new Color(0.70f, 0.72f, 0.74f);
        static readonly Color CabinetDarkTrim = new Color(0.24f, 0.25f, 0.27f);
        static readonly Color InteriorBoard = new Color(0.86f, 0.86f, 0.84f);
        static readonly Color BreakerBody = new Color(0.18f, 0.19f, 0.21f);
        static readonly Color BreakerSwitchOn = new Color(0.82f, 0.28f, 0.12f);
        static readonly Color BreakerSwitchTripped = new Color(0.12f, 0.12f, 0.12f);
        static readonly Color WarningYellow = new Color(0.95f, 0.76f, 0.06f);
        static readonly Color ConduitMetal = new Color(0.55f, 0.58f, 0.60f);
        static readonly Color BrassTerminal = new Color(0.78f, 0.62f, 0.24f);

        [MenuItem(Menu + "Rebuild Electric MCB Box", false, 44)]
        public static void BuildMenu()
        {
            Build();
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("[WeldingTraining] Electric MCB Box rebuilt.");
        }

        public static void Build()
        {
            Scene scene = SceneManager.GetActiveScene();
            Transform room = FindDeep(scene, RoomRoot);
            if (room == null)
            {
                Debug.LogWarning("[WeldingTraining] ElectricMCBBoxBuilder: '" + RoomRoot + "' not found; skipping build.");
                return;
            }

            Transform root = GetOrCreateChild(room, McbRootName);
            Undo.RecordObject(root, "Position MCB Box");
            root.position = DefaultPosition;
            root.rotation = DefaultRotation;
            root.localScale = Vector3.one;

            // Remove any old collider/renderer on the root
            var rootCol = root.GetComponent<Collider>();
            if (rootCol != null) Undo.DestroyObjectImmediate(rootCol);

            // Construct 3D Assembly
            BuildCabinet(root);
            BuildDoor(root);
            BuildConduitPipes(root);
            BuildInteriorBreakers(root);
            BuildStatusLeds(root);
            BuildSparkSystem(root);

            // Ensure runtime component is present and wired
            if (root.GetComponent<ElectricMCBBox>() == null)
            {
                Undo.AddComponent<ElectricMCBBox>(root.gameObject);
            }

            var mcb = root.GetComponent<ElectricMCBBox>();
            Undo.RecordObject(mcb, "Wire MCB component");

            // Wire serialized fields via SerializedObject
            var so = new SerializedObject(mcb);
            var lightProp = so.FindProperty("sparkLight");
            var particlesProp = so.FindProperty("sparkParticles");
            var smokeProp = so.FindProperty("smokeParticles");
            var audioProp = so.FindProperty("sparkAudio");
            var humProp = so.FindProperty("ambientHumAudio");
            var ledProp = so.FindProperty("faultLed");

            Transform sparkPt = root.Find("FaultSparkPoint");
            if (sparkPt != null)
            {
                var light = sparkPt.GetComponentInChildren<Light>();
                if (light != null && lightProp != null) lightProp.objectReferenceValue = light;

                var sp = sparkPt.Find("SparkParticles");
                if (sp != null && particlesProp != null) particlesProp.objectReferenceValue = sp.GetComponent<ParticleSystem>();

                var sm = sparkPt.Find("SmokeParticles");
                if (sm != null && smokeProp != null) smokeProp.objectReferenceValue = sm.GetComponent<ParticleSystem>();
            }

            var aud = root.GetComponent<AudioSource>();
            if (aud != null && audioProp != null) audioProp.objectReferenceValue = aud;

            Transform hum = root.Find("MainsHumAudio");
            if (hum != null && humProp != null) humProp.objectReferenceValue = hum.GetComponent<AudioSource>();

            Transform faultLedT = root.Find("Indicators/LED_Fault");
            if (faultLedT != null && ledProp != null) ledProp.objectReferenceValue = faultLedT.GetComponent<Renderer>();

            so.ApplyModifiedProperties();

            EditorUtility.SetDirty(mcb);
            EditorSceneManager.MarkSceneDirty(scene);
        }

        // ================================================================ Assembly Builders

        static void BuildCabinet(Transform root)
        {
            Transform cabinet = GetOrCreateChild(root, "Cabinet");
            cabinet.localPosition = Vector3.zero;
            cabinet.localRotation = Quaternion.identity;
            cabinet.localScale = Vector3.one;

            // Backplate
            Transform back = GetOrCreateChild(cabinet, "Backplate");
            SetBox(back, new Vector3(0f, 0f, -0.06f), new Vector3(0.52f, 0.72f, 0.025f), "MCB_Cabinet_Back", CabinetDarkTrim, 0.4f, 0.4f);

            // Left Wall
            Transform left = GetOrCreateChild(cabinet, "LeftWall");
            SetBox(left, new Vector3(-0.25f, 0f, 0f), new Vector3(0.02f, 0.72f, 0.14f), "MCB_Cabinet_Body", CabinetGrey, 0.65f, 0.45f);

            // Right Wall
            Transform right = GetOrCreateChild(cabinet, "RightWall");
            SetBox(right, new Vector3(0.25f, 0f, 0f), new Vector3(0.02f, 0.72f, 0.14f), "MCB_Cabinet_Body", CabinetGrey, 0.65f, 0.45f);

            // Top Wall
            Transform top = GetOrCreateChild(cabinet, "TopWall");
            SetBox(top, new Vector3(0f, 0.35f, 0f), new Vector3(0.52f, 0.02f, 0.14f), "MCB_Cabinet_Body", CabinetGrey, 0.65f, 0.45f);

            // Bottom Wall
            Transform bottom = GetOrCreateChild(cabinet, "BottomWall");
            SetBox(bottom, new Vector3(0f, -0.35f, 0f), new Vector3(0.52f, 0.02f, 0.14f), "MCB_Cabinet_Body", CabinetGrey, 0.65f, 0.45f);

            // Wall mounting brackets (top and bottom flanges)
            Transform topFlange = GetOrCreateChild(cabinet, "MountFlange_Top");
            SetBox(topFlange, new Vector3(0f, 0.38f, -0.065f), new Vector3(0.44f, 0.04f, 0.008f), "MCB_Cabinet_Trim", CabinetDarkTrim, 0.7f, 0.5f);

            Transform bottomFlange = GetOrCreateChild(cabinet, "MountFlange_Bottom");
            SetBox(bottomFlange, new Vector3(0f, -0.38f, -0.065f), new Vector3(0.44f, 0.04f, 0.008f), "MCB_Cabinet_Trim", CabinetDarkTrim, 0.7f, 0.5f);

            // Cabinet top header warning badge (always visible)
            Transform headerBadge = GetOrCreateChild(cabinet, "HeaderWarningBadge");
            SetBox(headerBadge, new Vector3(0f, 0.335f, 0.072f), new Vector3(0.32f, 0.028f, 0.005f), "MCB_Warning_Plate", WarningYellow, 0.1f, 0.6f);

            Transform badgeText = GetOrCreateChild(headerBadge, "BadgeText");
            if (badgeText.GetComponent<TextMesh>() == null) Undo.AddComponent(badgeText.gameObject, typeof(TextMesh));
            var btm = badgeText.GetComponent<TextMesh>();
            Undo.RecordObject(btm, "Badge text");
            btm.text = "MAIN DISTRIBUTION - 415V";
            btm.fontSize = 28;
            btm.characterSize = 0.0016f;
            btm.anchor = TextAnchor.MiddleCenter;
            btm.alignment = TextAlignment.Center;
            btm.color = Color.black;
            badgeText.localPosition = new Vector3(0f, 0f, 0.004f);
            badgeText.localRotation = Quaternion.identity;
            badgeText.localScale = Vector3.one;
        }

        static void BuildDoor(Transform root)
        {
            // Hinged on the left edge, swung wide open at -72 degrees to showcase breakers and active sparks!
            Transform doorPivot = GetOrCreateChild(root, "DoorHinge");
            doorPivot.localPosition = new Vector3(-0.25f, 0f, 0.07f);
            doorPivot.localRotation = Quaternion.Euler(0f, -72f, 0f);
            doorPivot.localScale = Vector3.one;

            Transform doorPanel = GetOrCreateChild(doorPivot, "DoorPanel");
            SetBox(doorPanel, new Vector3(0.25f, 0f, 0f), new Vector3(0.50f, 0.70f, 0.016f), "MCB_Door_Metal", CabinetGrey, 0.65f, 0.45f);

            // Handle on outer edge of door
            Transform handle = GetOrCreateChild(doorPanel, "Handle");
            SetBox(handle, new Vector3(0.21f, 0f, 0.022f), new Vector3(0.025f, 0.12f, 0.035f), "MCB_Handle_Chrome", new Color(0.85f, 0.88f, 0.90f), 0.95f, 0.85f);

            // Warning Plate on the door
            Transform sign = GetOrCreateChild(doorPanel, "WarningPlate");
            SetBox(sign, new Vector3(0f, 0.12f, 0.011f), new Vector3(0.28f, 0.20f, 0.005f), "MCB_Warning_Plate", WarningYellow, 0.1f, 0.6f);

            Transform textT = GetOrCreateChild(sign, "DangerText");
            if (textT.GetComponent<TextMesh>() == null) Undo.AddComponent(textT.gameObject, typeof(TextMesh));
            var tm = textT.GetComponent<TextMesh>();
            Undo.RecordObject(tm, "Warning label text");
            tm.text = "DANGER\n415V 3-PHASE\nELECTRICAL HAZARD";
            tm.fontSize = 38;
            tm.characterSize = 0.0017f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = Color.black;
            textT.localPosition = new Vector3(0f, 0f, 0.006f);
            textT.localRotation = Quaternion.identity;
            textT.localScale = Vector3.one;
        }

        static void BuildConduitPipes(Transform root)
        {
            Transform conduitRoot = GetOrCreateChild(root, "Conduits");
            conduitRoot.localPosition = Vector3.zero;
            conduitRoot.localRotation = Quaternion.identity;
            conduitRoot.localScale = Vector3.one;

            // Top electrical supply pipe going up toward ceiling (length ~2.2m)
            Transform topPipe = GetOrCreateChild(conduitRoot, "Conduit_TopSupply");
            SetCylinder(topPipe, new Vector3(0.12f, 1.45f, 0f), new Vector3(0.038f, 1.1f, 0.038f), "MCB_Conduit_Steel", ConduitMetal, 0.85f, 0.65f, Quaternion.identity);

            Transform topCoupler = GetOrCreateChild(conduitRoot, "Coupler_Top");
            SetCylinder(topCoupler, new Vector3(0.12f, 0.37f, 0f), new Vector3(0.052f, 0.025f, 0.052f), "MCB_Brass_Fitting", BrassTerminal, 0.8f, 0.7f, Quaternion.identity);

            // Bottom output pipe going down toward welding equipment/floor (length ~1.5m)
            Transform bottomPipe = GetOrCreateChild(conduitRoot, "Conduit_BottomFeed");
            SetCylinder(bottomPipe, new Vector3(-0.12f, -1.10f, 0f), new Vector3(0.038f, 0.75f, 0.038f), "MCB_Conduit_Steel", ConduitMetal, 0.85f, 0.65f, Quaternion.identity);

            Transform bottomCoupler = GetOrCreateChild(conduitRoot, "Coupler_Bottom");
            SetCylinder(bottomCoupler, new Vector3(-0.12f, -0.37f, 0f), new Vector3(0.052f, 0.025f, 0.052f), "MCB_Brass_Fitting", BrassTerminal, 0.8f, 0.7f, Quaternion.identity);
        }

        static void BuildInteriorBreakers(Transform root)
        {
            Transform interior = GetOrCreateChild(root, "Interior");
            interior.localPosition = Vector3.zero;
            interior.localRotation = Quaternion.identity;
            interior.localScale = Vector3.one;

            // Insulation mounting board
            Transform board = GetOrCreateChild(interior, "InsulationBoard");
            SetBox(board, new Vector3(0f, 0f, -0.045f), new Vector3(0.48f, 0.68f, 0.015f), "MCB_InsulationBoard", InteriorBoard, 0.05f, 0.25f);

            // Top DIN Rail
            Transform railTop = GetOrCreateChild(interior, "DIN_Rail_Top");
            SetBox(railTop, new Vector3(0f, 0.13f, -0.032f), new Vector3(0.44f, 0.035f, 0.01f), "MCB_DIN_Rail", new Color(0.75f, 0.77f, 0.80f), 0.9f, 0.75f);

            // Bottom DIN Rail
            Transform railBottom = GetOrCreateChild(interior, "DIN_Rail_Bottom");
            SetBox(railBottom, new Vector3(0f, -0.13f, -0.032f), new Vector3(0.44f, 0.035f, 0.01f), "MCB_DIN_Rail", new Color(0.75f, 0.77f, 0.80f), 0.9f, 0.75f);

            // Main 3-Phase Isolator Switch (top left)
            Transform mainIso = GetOrCreateChild(interior, "Main_Isolator_3Phase");
            SetBox(mainIso, new Vector3(-0.15f, 0.13f, -0.01f), new Vector3(0.085f, 0.09f, 0.055f), "MCB_Breaker_Body", BreakerBody, 0.1f, 0.5f);

            Transform mainIsoHandle = GetOrCreateChild(mainIso, "ToggleHandle");
            SetBox(mainIsoHandle, new Vector3(0f, 0.018f, 0.03f), new Vector3(0.065f, 0.022f, 0.025f), "MCB_Switch_Red", new Color(0.85f, 0.15f, 0.12f), 0.1f, 0.6f);

            // Row of Circuit Breakers (Top rail: 6 individual MCBs)
            for (int i = 0; i < 6; i++)
            {
                float x = -0.06f + i * 0.042f;
                Transform mcb = GetOrCreateChild(interior, "MCB_Switch_" + (i + 1));
                SetBox(mcb, new Vector3(x, 0.13f, -0.01f), new Vector3(0.036f, 0.082f, 0.05f), "MCB_Breaker_Body", BreakerBody, 0.1f, 0.5f);

                // Switch toggle
                Transform toggle = GetOrCreateChild(mcb, "Toggle");
                bool isTripped = (i == 4); // Breaker 5 is the tripped / sparking breaker!
                Color switchCol = isTripped ? BreakerSwitchTripped : BreakerSwitchOn;

                SetBox(toggle, new Vector3(0f, isTripped ? -0.015f : 0.015f, 0.028f), new Vector3(0.016f, 0.024f, 0.022f), isTripped ? "MCB_Switch_Tripped" : "MCB_Switch_On", switchCol, 0.1f, 0.5f);
            }

            // Lower rail: Auxiliary contactors & terminal blocks
            Transform contactor = GetOrCreateChild(interior, "Aux_Contactor");
            SetBox(contactor, new Vector3(-0.11f, -0.13f, -0.012f), new Vector3(0.12f, 0.075f, 0.045f), "MCB_Breaker_Body", BreakerBody, 0.1f, 0.5f);

            Transform neutralBar = GetOrCreateChild(interior, "NeutralBusbar");
            SetBox(neutralBar, new Vector3(0.08f, -0.24f, -0.03f), new Vector3(0.20f, 0.022f, 0.018f), "MCB_Brass_Fitting", BrassTerminal, 0.8f, 0.7f);

            Transform earthBar = GetOrCreateChild(interior, "EarthBusbar");
            SetBox(earthBar, new Vector3(0.08f, 0.28f, -0.03f), new Vector3(0.20f, 0.022f, 0.018f), "MCB_Brass_Fitting", BrassTerminal, 0.8f, 0.7f);

            // Charred/fault terminal on Breaker 5 (where sparks emit!)
            Transform charredSpot = GetOrCreateChild(interior, "CharredFaultSpot");
            SetBox(charredSpot, new Vector3(0.108f, 0.095f, 0.012f), new Vector3(0.045f, 0.045f, 0.01f), "MCB_Charred_Terminal", new Color(0.06f, 0.06f, 0.07f), 0.1f, 0.1f);
        }

        static void BuildStatusLeds(Transform root)
        {
            Transform indicators = GetOrCreateChild(root, "Indicators");
            indicators.localPosition = new Vector3(0f, 0.30f, 0.075f);
            indicators.localRotation = Quaternion.identity;
            indicators.localScale = Vector3.one;

            // Green Power OK LED
            Transform powerLed = GetOrCreateChild(indicators, "LED_Power");
            SetSphere(powerLed, new Vector3(-0.06f, 0f, 0f), 0.018f, "MCB_LED_Green", new Color(0.1f, 0.95f, 0.15f));

            // Red Fault LED (pulsed by runtime script)
            Transform faultLed = GetOrCreateChild(indicators, "LED_Fault");
            SetSphere(faultLed, new Vector3(0.06f, 0f, 0f), 0.018f, "MCB_LED_Red", new Color(1.0f, 0.08f, 0.05f));
        }

        static void BuildSparkSystem(Transform root)
        {
            Transform faultPt = GetOrCreateChild(root, "FaultSparkPoint");
            faultPt.localPosition = new Vector3(0.108f, 0.095f, 0.025f);
            faultPt.localRotation = Quaternion.Euler(-15f, 0f, 0f);
            faultPt.localScale = Vector3.one;

            // 1. Spark Particles
            Transform sp = GetOrCreateChild(faultPt, "SparkParticles");
            var ps = sp.GetComponent<ParticleSystem>();
            if (ps == null) ps = sp.gameObject.AddComponent<ParticleSystem>();
            ConfigureSparkParticles(ps);

            // 2. Smoke Particles
            Transform sm = GetOrCreateChild(faultPt, "SmokeParticles");
            var smPs = sm.GetComponent<ParticleSystem>();
            if (smPs == null) smPs = sm.gameObject.AddComponent<ParticleSystem>();
            ConfigureSmokeParticles(smPs);

            // 3. Spark Light
            Transform lt = GetOrCreateChild(faultPt, "SparkLight");
            var light = lt.GetComponent<Light>();
            if (light == null) light = lt.gameObject.AddComponent<Light>();
            Undo.RecordObject(light, "Configure spark light");
            light.type = LightType.Point;
            light.color = new Color(0.68f, 0.88f, 1.0f);
            light.range = 5.2f;
            light.intensity = 0f;
            light.shadows = LightShadows.None;
            light.enabled = false;

            // 4. Audio Sources
            var sparkAudio = root.GetComponent<AudioSource>();
            if (sparkAudio == null) sparkAudio = root.gameObject.AddComponent<AudioSource>();
            Undo.RecordObject(sparkAudio, "Spark audio");
            sparkAudio.spatialBlend = 1.0f;
            sparkAudio.rolloffMode = AudioRolloffMode.Linear;
            sparkAudio.minDistance = 1.8f;
            sparkAudio.maxDistance = 20.0f;

            Transform hum = GetOrCreateChild(root, "MainsHumAudio");
            var humAudio = hum.GetComponent<AudioSource>();
            if (humAudio == null) humAudio = hum.gameObject.AddComponent<AudioSource>();
            Undo.RecordObject(humAudio, "Hum audio");
            humAudio.spatialBlend = 1.0f;
            humAudio.rolloffMode = AudioRolloffMode.Linear;
            humAudio.minDistance = 0.8f;
            humAudio.maxDistance = 6.0f;
        }

        static void ConfigureSparkParticles(ParticleSystem ps)
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.duration = 1.0f;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.18f, 0.42f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(4.5f, 9.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.015f, 0.045f);
            main.gravityModifier = 2.8f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 80;

            var emission = ps.emission;
            emission.enabled = false;

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 42f;
            shape.radius = 0.015f;
            shape.rotation = Vector3.zero;

            var color = ps.colorOverLifetime;
            color.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(0.85f, 0.95f, 1.0f), 0f),
                    new GradientColorKey(new Color(1.0f, 0.72f, 0.15f), 0.35f),
                    new GradientColorKey(new Color(0.92f, 0.22f, 0.04f), 1f)
                },
                new[]
                {
                    new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(1f, 0.7f),
                    new GradientAlphaKey(0f, 1f)
                });
            color.color = new ParticleSystem.MinMaxGradient(grad);

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            if (renderer != null)
            {
                renderer.renderMode = ParticleSystemRenderMode.Stretch;
                renderer.velocityScale = 0.038f;
                renderer.lengthScale = 2.2f;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;

                var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/WeldingTraining/Fire_Particles.mat");
                if (mat != null) renderer.sharedMaterial = mat;
            }
        }

        static void ConfigureSmokeParticles(ParticleSystem ps)
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.duration = 1.0f;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1.2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.2f, 0.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.22f);
            main.gravityModifier = -0.05f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 20;

            var emission = ps.emission;
            emission.enabled = false;

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.02f;

            var color = ps.colorOverLifetime;
            color.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(new Color(0.45f, 0.45f, 0.48f), 0f), new GradientColorKey(new Color(0.25f, 0.25f, 0.28f), 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.45f, 0.2f), new GradientAlphaKey(0f, 1f) });
            color.color = new ParticleSystem.MinMaxGradient(grad);

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            if (renderer != null)
            {
                renderer.renderMode = ParticleSystemRenderMode.Billboard;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/WeldingTraining/Smoke_Particles.mat");
                if (mat != null) renderer.sharedMaterial = mat;
            }
        }

        // ================================================================ Helpers & Placement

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

        static Transform GetOrCreateChild(Transform parent, string name)
        {
            var existing = parent.Find(name);
            if (existing != null)
            {
                existing.localPosition = Vector3.zero;
                existing.localRotation = Quaternion.identity;
                existing.localScale = Vector3.one;
                return existing;
            }

            var go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, "Create " + name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;
            return go.transform;
        }

        static void SetBox(Transform t, Vector3 localPos, Vector3 size, string matName, Color color, float metallic = 0.4f, float smoothness = 0.4f, Quaternion? localRot = null)
        {
            t.localPosition = localPos;
            t.localRotation = localRot ?? Quaternion.identity;
            t.localScale = size;

            if (t.GetComponent<MeshFilter>() == null) Undo.AddComponent(t.gameObject, typeof(MeshFilter));
            if (t.GetComponent<MeshRenderer>() == null) Undo.AddComponent(t.gameObject, typeof(MeshRenderer));

            var filter = t.GetComponent<MeshFilter>();
            Undo.RecordObject(filter, "Box mesh");
            filter.sharedMesh = FindBuiltinMesh(PrimitiveType.Cube);

            var mat = WeldingMatUtil.GetOrCreate(matName, color, metallic, smoothness);
            var mr = t.GetComponent<MeshRenderer>();
            Undo.RecordObject(mr, "Assign material");
            mr.sharedMaterial = mat;
        }

        static void SetCylinder(Transform t, Vector3 localPos, Vector3 size, string matName, Color color, float metallic = 0.8f, float smoothness = 0.6f, Quaternion? localRot = null)
        {
            t.localPosition = localPos;
            t.localRotation = localRot ?? Quaternion.identity;
            t.localScale = size;

            if (t.GetComponent<MeshFilter>() == null) Undo.AddComponent(t.gameObject, typeof(MeshFilter));
            if (t.GetComponent<MeshRenderer>() == null) Undo.AddComponent(t.gameObject, typeof(MeshRenderer));

            var filter = t.GetComponent<MeshFilter>();
            Undo.RecordObject(filter, "Cylinder mesh");
            filter.sharedMesh = FindBuiltinMesh(PrimitiveType.Cylinder);

            var mat = WeldingMatUtil.GetOrCreate(matName, color, metallic, smoothness);
            var mr = t.GetComponent<MeshRenderer>();
            Undo.RecordObject(mr, "Assign material");
            mr.sharedMaterial = mat;
        }

        static void SetSphere(Transform t, Vector3 localPos, float diameter, string matName, Color color)
        {
            t.localPosition = localPos;
            t.localRotation = Quaternion.identity;
            t.localScale = Vector3.one * diameter;

            if (t.GetComponent<MeshFilter>() == null) Undo.AddComponent(t.gameObject, typeof(MeshFilter));
            if (t.GetComponent<MeshRenderer>() == null) Undo.AddComponent(t.gameObject, typeof(MeshRenderer));

            var filter = t.GetComponent<MeshFilter>();
            Undo.RecordObject(filter, "Sphere mesh");
            filter.sharedMesh = FindBuiltinMesh(PrimitiveType.Sphere);

            var mat = WeldingMatUtil.GetOrCreate(matName, color, 0f, 0.75f);
            var mr = t.GetComponent<MeshRenderer>();
            Undo.RecordObject(mr, "Assign material");
            mr.sharedMaterial = mat;
        }

        static Mesh FindBuiltinMesh(PrimitiveType type)
        {
            var temp = GameObject.CreatePrimitive(type);
            var mesh = temp.GetComponent<MeshFilter>().sharedMesh;
            UnityEngine.Object.DestroyImmediate(temp);
            return mesh;
        }
    }
}
