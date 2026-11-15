using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WeldingTraining.EditorTools
{
    public static class GasCylinderBuilder
    {
        const string Menu = "Tools/Welding Training/";
        const string RackName = "GasBottleRack";
        const string SafetyName = "GasCylinders_Safety";
        const string HoseGroupName = "GasCylinders_Hoses";

        const float RackTopY = 0.30f;
        const float RailZ = 2.56f;
        const float ChainY = 1.05f;
        const float ChainRadius = 0.145f;

        const float BodyDiameter = 0.24f;
        const float BodyHeight = 1.13f;

        struct BottleSpec
        {
            public string Name;
            public Color Body;
            public Vector3 Base;
        }

        static readonly BottleSpec[] Specs =
        {
            new BottleSpec { Name = "GasBottle_Argon",     Body = new Color(0.10f, 0.45f, 0.52f), Base = new Vector3(-3.50f, RackTopY, 3.00f) },
            new BottleSpec { Name = "GasBottle_CO2",       Body = new Color(0.85f, 0.86f, 0.87f), Base = new Vector3(-2.90f, RackTopY, 3.00f) },
            new BottleSpec { Name = "GasBottle_Acetylene", Body = new Color(0.32f, 0.07f, 0.07f), Base = new Vector3(-2.30f, RackTopY, 3.00f) },
        };

        [MenuItem(Menu + "Build Detailed Gas Cylinders (2)", false, 1)]
        public static void Build()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.isLoaded)
            {
                Debug.LogError("[GasCylinders] No loaded scene.");
                return;
            }

            Transform room = FindDeep(scene, "WeldingTrainingRoom");
            if (room == null)
            {
                Debug.LogError("[GasCylinders] Could not find 'WeldingTrainingRoom'.");
                return;
            }

            Material bodyArgon = WeldingMatUtil.GetOrCreate("M_Gas_Argon", Specs[0].Body, 0.35f, 0.45f);
            Material bodyCo2 = WeldingMatUtil.GetOrCreate("M_Gas_CO2", Specs[1].Body, 0.35f, 0.45f);
            Material bodyAcetylene = WeldingMatUtil.GetOrCreate("M_Gas_Acetylene", Specs[2].Body, 0.35f, 0.45f);
            Material shoulder = WeldingMatUtil.GetOrCreate("M_Gas_Shoulder", new Color(0.92f, 0.90f, 0.80f), 0.2f, 0.4f);
            Material brass = WeldingMatUtil.GetOrCreate("M_Fitting_Brass", new Color(0.62f, 0.48f, 0.18f), 0.9f, 0.4f);
            Material steel = WeldingMatUtil.GetOrCreate("M_Fitting_Steel", new Color(0.45f, 0.46f, 0.48f), 0.85f, 0.45f);
            Material wheel = WeldingMatUtil.GetOrCreate("M_Valve_Handwheel", new Color(0.35f, 0.08f, 0.08f), 0.1f, 0.3f);
            Material gauge = WeldingMatUtil.GetOrCreate("M_Gauge_Face", new Color(0.90f, 0.90f, 0.88f), 0f, 0.5f);
            Material hose = WeldingMatUtil.GetOrCreate("M_Hose_Rubber", new Color(0.08f, 0.08f, 0.09f), 0f, 0.25f);
            Material chain = WeldingMatUtil.GetOrCreate("M_Chain_Galvanised", new Color(0.55f, 0.56f, 0.58f), 0.9f, 0.4f);

            Transform hoseGroup = RecreateGroup(room, HoseGroupName);
            Transform safety = RecreateGroup(room, SafetyName);

            var outlets = new List<Transform>();
            foreach (BottleSpec spec in Specs)
            {
                Material body = spec.Name == Specs[0].Name ? bodyArgon : spec.Name == Specs[1].Name ? bodyCo2 : bodyAcetylene;
                Transform root = GetOrCreateBottle(room, spec);
                ClearChildren(root);
                BuildBottle(root, body, shoulder, brass, steel, wheel, gauge);
                outlets.Add(BuildOutletAnchor(root));
            }

            BuildRail(safety, steel);
            foreach (BottleSpec spec in Specs) BuildChain(safety, chain, spec.Base.x, spec.Base.z);

            Transform inlet = GetOrCreateTorchInlet();
            for (int i = 0; i < Specs.Length; i++)
            {
                BuildHose(hoseGroup, hose, $"{Specs[i].Name}_Hose", outlets[i], inlet, Specs[i].Name == "GasBottle_Acetylene");
            }

            EditorSceneManager.MarkSceneDirty(scene);
            AssetDatabase.SaveAssets();

            Debug.Log("[GasCylinders] Built 3 detailed cylinders (Argon, CO2, Acetylene) with hoses and chain restraints.");
            if (inlet == null) Debug.LogWarning("[GasCylinders] No 'Torch' found; hoses were not created.");
        }

        [MenuItem(Menu + "Remove Detailed Gas Cylinders", false, 2)]
        public static void Remove()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.isLoaded) return;

            foreach (string name in new[] { SafetyName, HoseGroupName })
            {
                Transform t = FindDeep(scene, name);
                if (t != null) Undo.DestroyObjectImmediate(t.gameObject);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("[GasCylinders] Removed hose and safety chains. Bottle bodies were left alone.");
        }

        // ---------------------------------------------------------------- groups

        static Transform RecreateGroup(Transform room, string name)
        {
            Transform existing = null;
            for (int i = 0; i < room.childCount; i++)
            {
                if (room.GetChild(i).name == name) existing = room.GetChild(i);
            }

            if (existing != null) Undo.DestroyObjectImmediate(existing.gameObject);

            var go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, "Create " + name);
            Undo.SetTransformParent(go.transform, room, "Parent " + name);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;
            return go.transform;
        }

        static Transform GetOrCreateBottle(Transform room, BottleSpec spec)
        {
            Transform root = null;
            for (int i = 0; i < room.childCount; i++)
            {
                if (room.GetChild(i).name == spec.Name) root = room.GetChild(i);
            }

            if (root == null)
            {
                var go = new GameObject(spec.Name);
                Undo.RegisterCreatedObjectUndo(go, "Create " + spec.Name);
                Undo.SetTransformParent(go.transform, room, "Parent " + spec.Name);
                root = go.transform;
            }

            Undo.RecordObject(root, "Place " + spec.Name);
            root.localPosition = spec.Base;
            root.localRotation = Quaternion.identity;
            root.localScale = Vector3.one;
            return root;
        }

        static void ClearChildren(Transform root)
        {
            foreach (Component c in root.GetComponents<MeshFilter>()) Undo.DestroyObjectImmediate(c);
            foreach (Component c in root.GetComponents<MeshRenderer>()) Undo.DestroyObjectImmediate(c);
            foreach (Component c in root.GetComponents<Collider>()) Undo.DestroyObjectImmediate(c);

            for (int i = root.childCount - 1; i >= 0; i--)
            {
                Undo.DestroyObjectImmediate(root.GetChild(i).gameObject);
            }
        }

        // ---------------------------------------------------------------- bottle

        static void BuildBottle(Transform root, Material body, Material shoulder, Material brass,
            Material steel, Material wheel, Material gauge)
        {
            Part(root, "Foot_Ring", PrimitiveType.Cylinder, new Vector3(0f, 0.020f, 0f), new Vector3(0.130f, 0.020f, 0.130f), Vector3.zero, body);
            Part(root, "Body", PrimitiveType.Cylinder, new Vector3(0f, 0.605f, 0f), new Vector3(0.120f, 0.565f, 0.120f), Vector3.zero, body);
            Part(root, "Shoulder", PrimitiveType.Sphere, new Vector3(0f, 1.170f, 0f), new Vector3(0.240f, 0.140f, 0.240f), Vector3.zero, body);
            Part(root, "Shoulder_Band", PrimitiveType.Cylinder, new Vector3(0f, 1.190f, 0f), new Vector3(0.100f, 0.025f, 0.100f), Vector3.zero, shoulder);
            Part(root, "Neck", PrimitiveType.Cylinder, new Vector3(0f, 1.200f, 0f), new Vector3(0.0425f, 0.050f, 0.0425f), Vector3.zero, steel);
            Part(root, "Valve_Block", PrimitiveType.Cube, new Vector3(0f, 1.275f, 0f), new Vector3(0.075f, 0.100f, 0.075f), Vector3.zero, brass);
            Part(root, "Valve_Bonnet", PrimitiveType.Cylinder, new Vector3(0f, 1.345f, 0f), new Vector3(0.0275f, 0.0275f, 0.0275f), Vector3.zero, brass);
            Part(root, "Handwheel_Stem", PrimitiveType.Cylinder, new Vector3(0f, 1.390f, 0f), new Vector3(0.008f, 0.025f, 0.008f), Vector3.zero, steel);
            Part(root, "Handwheel", PrimitiveType.Cylinder, new Vector3(0f, 1.418f, 0f), new Vector3(0.0625f, 0.008f, 0.0625f), Vector3.zero, wheel);

            Part(root, "Regulator_Body", PrimitiveType.Cube, new Vector3(0f, 1.275f, 0.085f), new Vector3(0.085f, 0.075f, 0.080f), Vector3.zero, brass);
            Part(root, "Gauge_Outlet_Bezel", PrimitiveType.Cylinder, new Vector3(0f, 1.350f, 0.132f), new Vector3(0.030f, 0.011f, 0.030f), new Vector3(90f, 0f, 0f), steel);
            Part(root, "Gauge_Outlet_Face", PrimitiveType.Cylinder, new Vector3(0f, 1.350f, 0.142f), new Vector3(0.024f, 0.012f, 0.024f), new Vector3(90f, 0f, 0f), gauge);
            Part(root, "Gauge_Inlet_Bezel", PrimitiveType.Cylinder, new Vector3(0f, 1.215f, 0.128f), new Vector3(0.025f, 0.010f, 0.025f), new Vector3(90f, 0f, 0f), steel);
            Part(root, "Gauge_Inlet_Face", PrimitiveType.Cylinder, new Vector3(0f, 1.215f, 0.135f), new Vector3(0.020f, 0.011f, 0.020f), new Vector3(90f, 0f, 0f), gauge);
            Part(root, "Outlet_Barb", PrimitiveType.Cylinder, new Vector3(0f, 1.200f, 0.172f), new Vector3(0.015f, 0.0275f, 0.015f), new Vector3(90f, 0f, 0f), brass);
            Part(root, "Hose_Collar", PrimitiveType.Cylinder, new Vector3(0f, 1.200f, 0.205f), new Vector3(0.021f, 0.0175f, 0.021f), new Vector3(90f, 0f, 0f), steel);

            var capsule = root.gameObject.AddComponent<CapsuleCollider>();
            Undo.RecordObject(capsule, "Fit bottle collider");
            capsule.direction = 1;
            capsule.radius = BodyDiameter * 0.58f;
            capsule.height = BodyHeight + 0.2f;
            capsule.center = new Vector3(0f, (BodyHeight + 0.2f) * 0.5f, 0f);
        }

        static Transform BuildOutletAnchor(Transform root)
        {
            var go = new GameObject("Hose_Outlet");
            Undo.RegisterCreatedObjectUndo(go, "Create hose outlet");
            Undo.SetTransformParent(go.transform, root, "Parent hose outlet");
            go.transform.localPosition = new Vector3(0f, 1.200f, 0.232f);
            return go.transform;
        }

        static GameObject Part(Transform parent, string name, PrimitiveType type, Vector3 localPos,
            Vector3 localScale, Vector3 euler, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;

            Undo.RegisterCreatedObjectUndo(go, "Create " + name);
            Undo.SetTransformParent(go.transform, parent, "Parent " + name);

            Collider col = go.GetComponent<Collider>();
            if (col != null) Undo.DestroyObjectImmediate(col);

            Undo.RecordObject(go.transform, "Pose " + name);
            go.transform.localPosition = localPos;
            go.transform.localEulerAngles = euler;
            go.transform.localScale = localScale;

            MeshRenderer mr = go.GetComponent<MeshRenderer>();
            Undo.RecordObject(mr, "Material " + name);
            mr.sharedMaterial = material;

            return go;
        }

        // ---------------------------------------------------------------- safety rail + chains

        static void BuildRail(Transform parent, Material steel)
        {
            Part(parent, "Safety_Rail", PrimitiveType.Cylinder, new Vector3(-3.2f, ChainY, RailZ), new Vector3(0.020f, 1.00f, 0.020f), new Vector3(0f, 0f, 90f), steel);

            float postHeight = ChainY - RackTopY;
            foreach (float x in new[] { -4.15f, -2.25f })
            {
                Part(parent, $"Safety_Post_{x:0.00}", PrimitiveType.Cylinder,
                    new Vector3(x, RackTopY + postHeight * 0.5f, RailZ),
                    new Vector3(0.025f, postHeight * 0.5f, 0.025f), Vector3.zero, steel);
            }
        }

        static void BuildChain(Transform parent, Material material, float bottleX, float bottleZ)
        {
            var control = new List<Vector3>
            {
                new Vector3(bottleX, ChainY + 0.01f, RailZ)
            };

            const int steps = 24;
            for (int i = 0; i <= steps; i++)
            {
                float theta = i / (float)steps * 350f * Mathf.Deg2Rad;
                float y = ChainY - 0.05f * Mathf.Sin(theta * 0.5f);
                control.Add(new Vector3(
                    bottleX + ChainRadius * Mathf.Sin(theta),
                    y,
                    bottleZ - ChainRadius * Mathf.Cos(theta)));
            }

            Vector3[] path = TubeMeshFactory.Resample(control, 2);

            var go = new GameObject($"Chain_{bottleX:0.00}");
            Undo.RegisterCreatedObjectUndo(go, "Create chain");
            Undo.SetTransformParent(go.transform, parent, "Parent chain");

            var filter = Undo.AddComponent<MeshFilter>(go);
            var mr = Undo.AddComponent<MeshRenderer>(go);
            Undo.RecordObject(filter, "Chain mesh");
            Undo.RecordObject(mr, "Chain material");
            filter.sharedMesh = TubeMeshFactory.Build(path, 0.011f, 6, go.name + "_Mesh");
            mr.sharedMaterial = material;
        }

        // ---------------------------------------------------------------- hose

        static Transform GetOrCreateTorchInlet()
        {
            Scene scene = SceneManager.GetActiveScene();
            Transform torch = FindDeep(scene, "Torch");
            if (torch == null) return null;

            // Clean up any old inlets attached directly to RightHand or Worker so hoses don't stick to the player
            Transform worker = FindDeep(scene, "Worker");
            if (worker != null)
            {
                var allTransforms = worker.GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < allTransforms.Length; i++)
                {
                    var t = allTransforms[i];
                    if (t != null && t.name == "Torch_Hose_Inlet" && !t.IsChildOf(torch))
                    {
                        Undo.DestroyObjectImmediate(t.gameObject);
                    }
                }
            }

            // Inlet must be parented directly to the Torch at the back of the torch handle (-Z)
            Transform existing = torch.Find("Torch_Hose_Inlet");
            if (existing != null)
            {
                existing.localPosition = new Vector3(0f, 0f, -0.221f);
                existing.localRotation = Quaternion.identity;
                existing.localScale = Vector3.one;
                return existing;
            }

            var go = new GameObject("Torch_Hose_Inlet");
            Undo.RegisterCreatedObjectUndo(go, "Create torch inlet");
            Undo.SetTransformParent(go.transform, torch, "Parent torch inlet");
            go.transform.localPosition = new Vector3(0f, 0f, -0.221f);
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;
            return go.transform;
        }

        static void BuildHose(Transform parent, Material material, string name, Transform outlet, Transform inlet, bool thick)
        {
            if (outlet == null || inlet == null) return;

            var go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, "Create hose");
            Undo.SetTransformParent(go.transform, parent, "Parent hose");

            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;

            var rig = Undo.AddComponent<HoseRig>(go);
            Undo.RecordObject(rig, "Wire hose");
            rig.start = outlet;
            rig.end = inlet;
            rig.material = material;
            rig.radius = thick ? 0.013f : 0.011f;
            rig.slack = thick ? 0.30f : 0.42f;
            rig.controlPoints = 6;
            rig.radialSegments = 8;
            rig.samplesPerSegment = 5;
            rig.Setup();
        }

        // ---------------------------------------------------------------- lookup

        static Transform FindDeep(Scene scene, string name)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                Transform t = FindDeep(root.transform, name);
                if (t != null) return t;
            }

            return null;
        }

        static Transform FindDeep(Transform root, string name)
        {
            if (root.name == name) return root;

            for (int i = 0; i < root.childCount; i++)
            {
                Transform t = FindDeep(root.GetChild(i), name);
                if (t != null) return t;
            }

            return null;
        }
    }
}
