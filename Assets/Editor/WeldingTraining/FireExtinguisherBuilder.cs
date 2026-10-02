using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WeldingTraining.EditorTools
{
    /// <summary>
    /// Rebuilds the wall-mounted FireExtinguisher as a recognisable CO2/foam unit instead of a
    /// bare cylinder primitive.
    ///
    /// Everything is authored in the root's LOCAL space, where +Z points out of the wall into the
    /// room (the root carries a 90 degree Y rotation), so the model reads the same way no matter
    /// where the user parked it on the wall.
    ///
    /// Design rules this builder follows, matching FireEmergencyBuilder:
    ///   - Idempotent: every part is looked up by name and reused, so re-running never stacks
    ///     duplicates and never disturbs the user's chosen wall position.
    ///   - Reuses the project's existing TubeMeshFactory for the hose curve and
    ///     WeldingMatUtil for materials, so nothing new is invented.
    ///   - The hose is a swept tube along a Catmull-Rom path, which is what makes it read as a
    ///     flexible rubber hose rather than a bent pipe.
    ///
    /// Menu: Tools/Welding Training/Rebuild Fire Extinguisher
    /// </summary>
    public static class FireExtinguisherBuilder
    {
        public const string Menu = "Tools/Welding Training/";

        const string RoomRoot = "WeldingTrainingRoom";
        const string ExtinguisherName = "FireExtinguisher";
        const string MeshRoot = "Assets/Meshes/WeldingTraining";

        // Body proportions, in metres. A 6 kg foam unit is roughly 0.17 m across and 0.52 m tall
        // on the body alone, with the valve and handle adding another ~0.10 m.
        const float BodyRadius = 0.085f;
        const float BodyHeight = 0.52f;
        const float BodyTop = BodyHeight * 0.5f;      // +0.26
        const float HoseRadius = 0.013f;

        static readonly Color RedBody = new Color(0.72f, 0.05f, 0.04f);
        static readonly Color RedDark = new Color(0.42f, 0.03f, 0.02f);
        static readonly Color RedGauge = new Color(0.55f, 0.05f, 0.04f);
        static readonly Color Silver = new Color(0.72f, 0.73f, 0.75f);
        static readonly Color Brass = new Color(0.72f, 0.55f, 0.22f);
        static readonly Color BlackRubber = new Color(0.05f, 0.05f, 0.06f);
        static readonly Color LabelWhite = new Color(0.90f, 0.90f, 0.88f);

        [MenuItem(Menu + "Rebuild Fire Extinguisher", false, 43)]
        public static void BuildMenu()
        {
            Build();
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("[WeldingTraining] Fire extinguisher rebuilt.");
        }

        /// <summary>Idempotent. Safe to call when the extinguisher does not exist yet.</summary>
        public static void Build()
        {
            Scene scene = SceneManager.GetActiveScene();
            Transform room = FindDeep(scene, RoomRoot);
            if (room == null)
            {
                Debug.LogWarning("[WeldingTraining] FireExtinguisherBuilder: '" + RoomRoot +
                                 "' not found; skipping extinguisher build.");
                return;
            }

            Transform root = FindDeep(room, ExtinguisherName);
            if (root == null) root = GetOrCreateChild(room, ExtinguisherName);

            // Remember where the user put it. Every part below is authored around the origin in
            // real-world metres, so the root transform is never touched and the wall position
            // survives a re-run.

            // The root used to BE the mesh: a Unity Cylinder primitive with localScale
            // (0.18, 0.30, 0.18). That non-uniform scale would squash every child part into a
            // pancake, so it has to go before anything else is authored. The tank is now the
            // "Tank" child and the collider is re-fitted below.
            UnityEditor.Undo.RecordObject(root, "Normalise extinguisher root");
            root.localScale = Vector3.one;

            var rootFilter = root.GetComponent<MeshFilter>();
            if (rootFilter != null)
            {
                var rootRenderer = root.GetComponent<MeshRenderer>();
                if (rootRenderer != null) UnityEditor.Undo.DestroyObjectImmediate(rootRenderer);
                UnityEditor.Undo.DestroyObjectImmediate(rootFilter);
            }

            BuildBody(root);
            BuildValveAndHandle(root);
            BuildHose(root);
            BuildLabel(root);

            // The old primitive capsule was sized for a plain cylinder; resize it to the new body
            // so interaction/collision still matches what the player sees.
            var col = root.GetComponent<CapsuleCollider>();
            if (col != null)
            {
                Undo.RecordObject(col, "Extinguisher collider");
                col.direction = 1;                 // +Y
                col.radius = BodyRadius;
                col.height = BodyHeight + 0.04f;   // slight overlap top and bottom
                col.center = Vector3.zero;
            }

            // Re-seat the model against the wall. Parts are authored around the local origin, so
            // the root still sits where the user put it; we only push it back until the rearmost
            // renderer bound touches the wall plane again. Doing it by measurement means the
            // taller valve/handle assembly cannot end up buried inside the wall.
            SeatOntoWall(root, scene);

            EditorSceneManager.MarkSceneDirty(scene);
        }

        // ================================================================ placement

        /// <summary>
        /// Pushes the extinguisher back along the wall normal until its rearmost renderer bound
        /// sits exactly on the wall's inner face. Whichever wall it is nearest to is used, so this
        /// keeps working if the user moves the extinguisher to a different side of the room.
        ///
        /// Renderer bounds are measured rather than assumed because the hose and handle stick out
        /// further than the tank, and only the tank is what touches the wall in a real bracket.
        /// </summary>
        static void SeatOntoWall(Transform root, Scene scene)
        {
            Transform wall = FindNearestWall(scene, root.position);
            if (wall == null) return;

            var box = wall.GetComponent<BoxCollider>();
            if (box == null) return;

            // Wall face on the side the extinguisher is currently on.
            bool onMinX = root.position.x < wall.position.x;
            float faceX = onMinX ? box.bounds.max.x : box.bounds.min.x;
            Vector3 inward = onMinX ? Vector3.right : Vector3.left;

            // Rearmost enabled renderer bound measured against that face.
            float rear = float.MaxValue;
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                if (!r.enabled) continue;
                rear = onMinX
                    ? Mathf.Min(rear, r.bounds.min.x)
                    : Mathf.Max(rear, r.bounds.max.x);
            }

            if (rear == float.MaxValue) return;

            float delta = faceX - rear;
            root.position += inward * delta;
        }

        /// <summary>The wall whose collider the given position is closest to.</summary>
        static Transform FindNearestWall(Scene scene, Vector3 position)
        {
            string[] names = { "Wall_West", "Wall_East", "Wall_North", "Wall_South" };
            Transform best = null;
            float bestDist = float.MaxValue;

            foreach (var n in names)
            {
                var t = FindDeep(scene, n);
                if (t == null) continue;

                var b = t.GetComponent<BoxCollider>();
                if (b == null) continue;

                float d = SqrDistanceToBox(b, position);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = t;
                }
            }

            return best;
        }

        /// <summary>
        /// Squared distance from a point to the closest point on an axis-aligned box.
        /// Collider has no SqrDistance, so clamp per axis.
        /// </summary>
        static float SqrDistanceToBox(BoxCollider box, Vector3 point)
        {
            Vector3 c = box.center;
            Vector3 h = box.size * 0.5f;
            Vector3 d = point - c;

            float sq = 0f;
            sq += Mathf.Max(Mathf.Abs(d.x) - h.x, 0f) * Mathf.Max(Mathf.Abs(d.x) - h.x, 0f);
            sq += Mathf.Max(Mathf.Abs(d.y) - h.y, 0f) * Mathf.Max(Mathf.Abs(d.y) - h.y, 0f);
            sq += Mathf.Max(Mathf.Abs(d.z) - h.z, 0f) * Mathf.Max(Mathf.Abs(d.z) - h.z, 0f);
            return sq;
        }

        // ================================================================ body

        static void BuildBody(Transform root)
        {
            // Main tank: a capsule reads better than a cylinder because it gives the rounded
            // shoulder and base a real extinguisher has.
            Transform tank = GetOrCreateChild(root, "Tank");
            SetCapsule(tank, BodyRadius * 2f, BodyHeight, "FireExtinguisher_Body", RedBody, 0.10f, 0.45f);

            // Darker band at the base, as a moulded foot ring.
            Transform foot = GetOrCreateChild(root, "FootRing");
            SetCylinderY(foot, BodyRadius * 2.06f, 0.035f, "FireExtinguisher_Base", RedDark, 0.10f, 0.35f);
            foot.localPosition = new Vector3(0f, -BodyTop + 0.012f, 0f);

            // Neck collar joining the tank to the valve.
            Transform collar = GetOrCreateChild(root, "NeckCollar");
            SetCylinderY(collar, BodyRadius * 0.86f, 0.05f, "FireExtinguisher_Metal", Silver, 0.85f, 0.55f);
            collar.localPosition = new Vector3(0f, BodyTop + 0.018f, 0f);
        }

        /// <summary>
        /// Local-space Z of the tank's outer surface, measured from the actual rendered bounds
        /// rather than assumed. Falls back to BodyRadius if the tank somehow has no renderer.
        /// </summary>
        static float TankSurfaceZ(Transform root)
        {
            Transform tank = root.Find("Tank");
            if (tank == null) return BodyRadius;

            var mf = tank.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null) return BodyRadius;

            // bounds are in the tank's own local space; scale converts to the root's space.
            float meshRadius = Mathf.Max(mf.sharedMesh.bounds.extents.z, mf.sharedMesh.bounds.extents.x);
            return meshRadius * tank.localScale.z;
        }

        // ================================================================ valve, handle, gauge

        static void BuildValveAndHandle(Transform root)
        {
            const float valveY = BodyTop + 0.075f;

            // Brass valve block the hose actually screws into.
            Transform valve = GetOrCreateChild(root, "ValveBlock");
            SetCylinderY(valve, 0.030f, 0.055f, "FireExtinguisher_Brass", Brass, 0.80f, 0.55f);
            valve.localPosition = new Vector3(0f, valveY, 0f);

            // Upright carry handle plus the squeeze lever above it. Two thin bars read as a
            // mechanism from across the room; one would just look like a stick.
            Transform grip = GetOrCreateChild(root, "HandleGrip");
            SetBox(grip, new Vector3(0.020f, 0.011f, 0.088f), "FireExtinguisher_Metal", Silver, 0.85f, 0.60f);
            grip.localPosition = new Vector3(0f, valveY + 0.030f, 0.030f);

            Transform lever = GetOrCreateChild(root, "HandleLever");
            SetBox(lever, new Vector3(0.016f, 0.009f, 0.100f), "FireExtinguisher_Metal", Silver, 0.85f, 0.60f);
            lever.localPosition = new Vector3(0f, valveY + 0.049f, 0.036f);
            lever.localRotation = Quaternion.Euler(-7f, 0f, 0f);

            // Safety pin: a thin ring through the handle. The PASS method depends on it, so it
            // should be visible.
            Transform pin = GetOrCreateChild(root, "SafetyPin");
            SetTorusLike(pin, 0.013f, "FireExtinguisher_Brass", Brass);
            pin.localPosition = new Vector3(0f, valveY + 0.010f, 0.052f);
            pin.localRotation = Quaternion.Euler(90f, 0f, 0f);

            // Pressure gauge: a red disc facing out of the wall, with a pale needle bar.
            Transform gauge = GetOrCreateChild(root, "Gauge");
            SetCylinderZ(gauge, 0.030f, 0.010f, "FireExtinguisher_Gauge", RedGauge, 0.10f, 0.70f);
            gauge.localPosition = new Vector3(0f, valveY + 0.008f, 0.040f);

            Transform needle = GetOrCreateChild(root, "GaugeNeedle");
            SetBox(needle, new Vector3(0.0035f, 0.020f, 0.004f), "FireExtinguisher_Label", LabelWhite, 0f, 0.30f);
            needle.localPosition = new Vector3(0f, valveY + 0.010f, 0.047f);
            needle.localRotation = Quaternion.Euler(0f, 0f, 28f);
        }

        // ================================================================ hose

        static void BuildHose(Transform root)
        {
            const float valveY = BodyTop + 0.075f;

            // Local-space path: out of the valve, up and over the shoulder, then draped down the
            // front-left of the tank with the nozzle hanging near the base. Mirrors the reference.
            var control = new List<Vector3>
            {
                new Vector3( 0.000f, valveY - 0.020f, 0.020f),
                new Vector3( 0.030f, valveY + 0.010f, 0.052f),
                new Vector3( 0.068f, valveY + 0.014f, 0.070f),
                new Vector3( 0.092f, valveY - 0.060f, 0.082f),
                new Vector3( 0.100f, valveY - 0.170f, 0.086f),
                new Vector3( 0.098f, valveY - 0.290f, 0.082f),
                new Vector3( 0.088f, valveY - 0.370f, 0.070f),
            };

            Vector3[] path = TubeMeshFactory.Resample(control, 7);

            Transform hose = GetOrCreateChild(root, "Hose");
            hose.localPosition = Vector3.zero;
            hose.localRotation = Quaternion.identity;
            hose.localScale = Vector3.one;

            var mesh = GetOrCreateAssetMesh("FireExtinguisher_Hose");
            TubeMeshFactory.WriteTo(mesh, path, HoseRadius, 8);

            if (hose.GetComponent<MeshFilter>() == null) Undo.AddComponent(hose.gameObject, typeof(MeshFilter));
            if (hose.GetComponent<MeshRenderer>() == null) Undo.AddComponent(hose.gameObject, typeof(MeshRenderer));

            var filter = hose.GetComponent<MeshFilter>();
            Undo.RecordObject(filter, "Hose mesh");
            filter.sharedMesh = mesh;

            ApplyLit(hose.GetComponent<MeshRenderer>(), "FireExtinguisher_Hose", BlackRubber, 0f, 0.28f);

            // Brass nozzle at the free end, angled slightly away from the tank.
            Transform nozzle = GetOrCreateChild(root, "Nozzle");
            SetCylinderZ(nozzle, 0.020f, 0.055f, "FireExtinguisher_Brass", Brass, 0.80f, 0.50f);
            nozzle.localPosition = path[path.Length - 1] + new Vector3(0f, -0.012f, 0.004f);
            nozzle.localRotation = Quaternion.Euler(96f, 0f, 0f);

            Transform collar = GetOrCreateChild(root, "HoseCollar");
            SetCylinderZ(collar, 0.030f, 0.022f, "FireExtinguisher_Brass", Brass, 0.80f, 0.50f);
            collar.localPosition = path[path.Length - 1] + new Vector3(0f, 0.022f, 0f);
            collar.localRotation = Quaternion.Euler(96f, 0f, 0f);
        }

        // ================================================================ label

        static void BuildLabel(Transform root)
        {
            // The reference carries a large instruction label on the upper front of the tank.
            //
            // The Z offsets MUST be derived from the tank's real rendered surface, not from
            // BodyRadius. Unity's capsule mesh has a radius of 0.5 at localScale 1, so the visible
            // surface sits at scale * 0.5 - but hard-coding that is exactly what previously buried
            // the plate and all of its text a few millimetres inside the tank. Measure the mesh
            // bounds instead so the label provably sits proud of whatever tank mesh is in use.
            float surfaceZ = TankSurfaceZ(root);

            Transform plate = GetOrCreateChild(root, "LabelPlate");
            SetBox(plate, new Vector3(0.105f, 0.150f, 0.004f), "FireExtinguisher_Label", LabelWhite, 0f, 0.28f);
            plate.localPosition = new Vector3(0f, 0.075f, surfaceZ + 0.002f);

            // Front text sits just proud of the plate so it never z-fights with it.
            float z = surfaceZ + 0.0055f;

            // TextMesh faces its own local +Z. The root's 90 degree Y rotation already turns that
            // into world +X (out of the wall, toward the viewer), so the labels must keep local
            // rotation identity. Adding a 180 degree Y here to "undo mirroring" instead turns the
            // text to face the wall, which renders it mirrored again from the room.
            var face = Quaternion.identity;

            AddLabelText(root, "LabelTitle", "FIRE EXTINGUISHER", 0.050f, 0.0125f,
                new Vector3(0f, 0.128f, z), 0.0075f, new Color(0.75f, 0.06f, 0.05f), face);

            AddLabelText(root, "LabelType", "FOAM SPRAY", 0.050f, 0.0090f,
                new Vector3(0f, 0.104f, z), 0.0060f, new Color(0.75f, 0.06f, 0.05f), face);

            // The PASS method, stacked the way it is printed on the label.
            string[] pass =
            {
                "P  PULL THE PIN",
                "A  AIM AT BASE OF FIRE",
                "S  SQUEEZE THE LEVER",
                "S  SWEEP SIDE TO SIDE",
            };

            float y = 0.070f;
            for (int i = 0; i < pass.Length; i++)
            {
                AddLabelText(root, "LabelPass" + i, pass[i], 0.050f, 0.0068f,
                    new Vector3(0f, y - i * 0.019f, z), 0.0042f, new Color(0.12f, 0.12f, 0.12f), face);
            }

            AddLabelText(root, "LabelFooter", "TEST BEFORE APPROACHING FIRE", 0.050f, 0.0052f,
                new Vector3(0f, -0.048f, z), 0.0034f, new Color(0.35f, 0.35f, 0.35f), face);
        }

        static void AddLabelText(Transform root, string name, string text, float size, float charSize,
                                 Vector3 localPos, float height, Color color, Quaternion? rotation = null)
        {
            Transform t = GetOrCreateChild(root, name);
            t.localPosition = localPos;
            t.localRotation = rotation ?? Quaternion.identity;
            t.localScale = Vector3.one;

            if (t.GetComponent<TextMesh>() == null) Undo.AddComponent(t.gameObject, typeof(TextMesh));
            if (t.GetComponent<MeshRenderer>() == null) Undo.AddComponent(t.gameObject, typeof(MeshRenderer));

            var tm = t.GetComponent<TextMesh>();
            Undo.RecordObject(tm, "Label text");
            tm.text = text;
            tm.fontSize = 64;
            tm.characterSize = charSize;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = color;

            // TextMesh faces +Z by default, which is already out of the wall. No flip needed.
            //
            // Do NOT clear sharedMaterial to "reset" it. TextMesh is normally given its font
            // material by Unity, but once a previous run nulled it the text renders as an invisible
            // quad forever. Re-assign the built-in font material if it is missing.
            var mr = t.GetComponent<MeshRenderer>();
            if (mr.sharedMaterial == null) mr.sharedMaterial = GetOrCreateFontMaterial();
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        /// <summary>
        /// Font material for the TextMesh labels, created once as a project asset.
        ///
        /// Unity 6 renamed the built-in extra font: GetBuiltinExtraResource("Arial.ttf") throws
        /// and "LegacyRuntime.ttf" is the supported name. Creating it as a real asset (rather than
        /// letting each TextMesh hold its own instance) keeps the builder idempotent and avoids
        /// leaking a material per label on every re-run.
        /// </summary>
        static Material GetOrCreateFontMaterial()
        {
            const string fontMatName = "FireExtinguisher_LabelFont";

            EnsureFolder(MeshRoot);
            string path = MeshRoot + "/" + fontMatName + ".mat";

            var existing = UnityEditor.AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;

            var font = UnityEditor.AssetDatabase.GetBuiltinExtraResource<Font>("LegacyRuntime.ttf");
            if (font == null) return null;

            var mat = new Material(font.material) { name = fontMatName };
            UnityEditor.AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        // ================================================================ mesh / material helpers

        static Mesh GetOrCreateAssetMesh(string name)
        {
            EnsureFolder(MeshRoot);
            string path = MeshRoot + "/" + name + ".asset";

            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh == null)
            {
                mesh = new Mesh { name = name };
                AssetDatabase.CreateAsset(mesh, path);
            }
            return mesh;
        }

        static void EnsureFolder(string root)
        {
            if (AssetDatabase.IsValidFolder(root)) return;

            string[] parts = root.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        static void SetCapsule(Transform t, float diameter, float height, string matName, Color color,
                               float metallic, float smoothness)
        {
            t.localPosition = Vector3.zero;
            t.localRotation = Quaternion.identity;
            t.localScale = Vector3.one;

            if (t.GetComponent<MeshFilter>() == null) Undo.AddComponent(t.gameObject, typeof(MeshFilter));
            if (t.GetComponent<MeshRenderer>() == null) Undo.AddComponent(t.gameObject, typeof(MeshRenderer));

            // Unity's capsule is 2 units tall and 1 unit wide at localScale 1.
            var filter = t.GetComponent<MeshFilter>();
            Undo.RecordObject(filter, "Capsule mesh");
            filter.sharedMesh = FindBuiltinMesh(PrimitiveType.Capsule);
            t.localScale = new Vector3(diameter, height * 0.5f, diameter);

            ApplyLit(t.GetComponent<MeshRenderer>(), matName, color, metallic, smoothness);
        }

        static void SetCylinderY(Transform t, float diameter, float height, string matName, Color color,
                                 float metallic, float smoothness)
        {
            t.localRotation = Quaternion.identity;

            if (t.GetComponent<MeshFilter>() == null) Undo.AddComponent(t.gameObject, typeof(MeshFilter));
            if (t.GetComponent<MeshRenderer>() == null) Undo.AddComponent(t.gameObject, typeof(MeshRenderer));

            var filter = t.GetComponent<MeshFilter>();
            Undo.RecordObject(filter, "Cylinder mesh");
            filter.sharedMesh = FindBuiltinMesh(PrimitiveType.Cylinder);
            t.localScale = new Vector3(diameter, height * 0.5f, diameter);

            ApplyLit(t.GetComponent<MeshRenderer>(), matName, color, metallic, smoothness);
        }

        /// <summary>Cylinder whose axis points out of the wall (+Z), for discs and nozzles.</summary>
        static void SetCylinderZ(Transform t, float diameter, float depth, string matName, Color color,
                                 float metallic, float smoothness)
        {
            t.localRotation = Quaternion.Euler(90f, 0f, 0f);

            if (t.GetComponent<MeshFilter>() == null) Undo.AddComponent(t.gameObject, typeof(MeshFilter));
            if (t.GetComponent<MeshRenderer>() == null) Undo.AddComponent(t.gameObject, typeof(MeshRenderer));

            var filter = t.GetComponent<MeshFilter>();
            Undo.RecordObject(filter, "Cylinder mesh");
            filter.sharedMesh = FindBuiltinMesh(PrimitiveType.Cylinder);
            t.localScale = new Vector3(diameter, depth * 0.5f, diameter);

            ApplyLit(t.GetComponent<MeshRenderer>(), matName, color, metallic, smoothness);
        }

        static void SetBox(Transform t, Vector3 size, string matName, Color color, float metallic, float smoothness)
        {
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

        /// <summary>
        /// A safety pin ring. Built from a flattened sphere so it needs no torus primitive, which
        /// Unity does not provide.
        /// </summary>
        static void SetTorusLike(Transform t, float diameter, string matName, Color color)
        {
            t.localRotation = Quaternion.identity;

            if (t.GetComponent<MeshFilter>() == null) Undo.AddComponent(t.gameObject, typeof(MeshFilter));
            if (t.GetComponent<MeshRenderer>() == null) Undo.AddComponent(t.gameObject, typeof(MeshRenderer));

            var filter = t.GetComponent<MeshFilter>();
            Undo.RecordObject(filter, "Pin mesh");
            filter.sharedMesh = FindBuiltinMesh(PrimitiveType.Cylinder);
            // Thin disc, squashed along its axis so it reads as a ring edge-on.
            t.localScale = new Vector3(diameter, 0.0035f, diameter);

            ApplyLit(t.GetComponent<MeshRenderer>(), matName, color, 0.85f, 0.55f);
        }

        static Mesh FindBuiltinMesh(PrimitiveType type)
        {
            var temp = GameObject.CreatePrimitive(type);
            var mesh = temp.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(temp);
            return mesh;
        }

        static void ApplyLit(MeshRenderer mr, string matName, Color color, float metallic, float smoothness)
        {
            var mat = WeldingMatUtil.GetOrCreate(matName, color, metallic, smoothness);
            Undo.RecordObject(mr, "Assign material");
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        // ================================================================ lookup helpers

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
            if (existing != null) return existing;

            var go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, "Create " + name);
            Undo.SetTransformParent(go.transform, parent, "Parent " + name);
            return go.transform;
        }
    }
}