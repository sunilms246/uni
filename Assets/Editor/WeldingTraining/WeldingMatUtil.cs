using UnityEditor;
using UnityEngine;

namespace WeldingTraining.EditorTools
{
    public static class WeldingMatUtil
    {
        public const string MaterialRoot = "Assets/Materials/WeldingTraining";

        static Shader _lit;

        public static Shader Lit
        {
            get
            {
                if (_lit == null)
                {
                    _lit = Shader.Find("Universal Render Pipeline/Lit")
                        ?? Shader.Find("Universal Render Pipeline/Simple Lit")
                        ?? Shader.Find("Standard")
                        ?? Shader.Find("Diffuse");
                }

                return _lit;
            }
        }

        public static void EnsureFolder()
        {
            if (AssetDatabase.IsValidFolder(MaterialRoot)) return;

            string[] parts = MaterialRoot.Split('/');
            string current = parts[0];

            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        public static Material GetOrCreate(string name, Color color, float metallic = 0f, float smoothness = 0.35f)
        {
            EnsureFolder();

            string path = MaterialRoot + "/" + name + ".mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (mat == null)
            {
                mat = new Material(Lit);
                AssetDatabase.CreateAsset(mat, path);
            }

            if (mat.shader != Lit) mat.shader = Lit;

            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);

            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
