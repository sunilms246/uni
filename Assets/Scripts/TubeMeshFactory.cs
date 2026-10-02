using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public static class TubeMeshFactory
{
    public static Vector3[] Resample(IList<Vector3> control, int samplesPerSegment)
    {
        int count = control.Count;
        if (count < 2) return new Vector3[count];

        samplesPerSegment = Mathf.Max(1, samplesPerSegment);
        var result = new List<Vector3>((count - 1) * samplesPerSegment + 1);

        for (int i = 0; i < count - 1; i++)
        {
            Vector3 p0 = control[Mathf.Max(i - 1, 0)];
            Vector3 p1 = control[i];
            Vector3 p2 = control[i + 1];
            Vector3 p3 = control[Mathf.Min(i + 2, count - 1)];

            for (int s = 0; s < samplesPerSegment; s++)
            {
                result.Add(CatmullRom(p0, p1, p2, p3, s / (float)samplesPerSegment));
            }
        }

        result.Add(control[count - 1]);
        return result.ToArray();
    }

    static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float t2 = t * t;
        float t3 = t2 * t;

        return 0.5f * (2f * p1
                       + (-p0 + p2) * t
                       + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2
                       + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
    }

    public static Mesh Build(Vector3[] path, float radius, int radialSegments, string name)
    {
        var mesh = new Mesh { name = name };
        WriteTo(mesh, path, radius, radialSegments);
        return mesh;
    }

    public static void WriteTo(Mesh mesh, Vector3[] path, float radius, int radialSegments)
    {
        mesh.Clear();

        int rings = path.Length;
        radialSegments = Mathf.Max(3, radialSegments);
        if (rings < 2 || radius <= 0f) return;

        int perRing = radialSegments + 1;
        var vertices = new Vector3[rings * perRing];
        var normals = new Vector3[rings * perRing];
        var uv = new Vector2[rings * perRing];
        var tangents = new Vector3[rings * perRing];
        var triangles = new int[(rings - 1) * radialSegments * 6];

        for (int i = 0; i < rings; i++)
        {
            Vector3 t;
            if (i == 0) t = path[1] - path[0];
            else if (i == rings - 1) t = path[rings - 1] - path[rings - 2];
            else t = path[i + 1] - path[i - 1];

            tangents[i] = t.sqrMagnitude > 1e-10f ? t.normalized : Vector3.up;
        }

        Vector3 reference = Mathf.Abs(Vector3.Dot(tangents[0], Vector3.up)) > 0.9f ? Vector3.right : Vector3.up;
        Vector3 normal = Vector3.ProjectOnPlane(reference, tangents[0]).normalized;

        for (int i = 0; i < rings; i++)
        {
            if (i > 0)
            {
                normal = Quaternion.FromToRotation(tangents[i - 1], tangents[i]) * normal;
                normal = Vector3.ProjectOnPlane(normal, tangents[i]).normalized;
            }

            Vector3 binormal = Vector3.Cross(tangents[i], normal);

            for (int j = 0; j <= radialSegments; j++)
            {
                float a = j / (float)radialSegments * Mathf.PI * 2f;
                Vector3 dir = normal * Mathf.Cos(a) + binormal * Mathf.Sin(a);
                int idx = i * perRing + j;

                vertices[idx] = path[i] + dir * radius;
                normals[idx] = dir;
                uv[idx] = new Vector2(j / (float)radialSegments, i / (float)(rings - 1));
            }
        }

        int t2 = 0;
        for (int i = 0; i < rings - 1; i++)
        {
            for (int j = 0; j < radialSegments; j++)
            {
                int a = i * perRing + j;
                int b = a + perRing;
                int c = b + 1;
                int d = a + 1;

                triangles[t2++] = a;
                triangles[t2++] = b;
                triangles[t2++] = d;
                triangles[t2++] = b;
                triangles[t2++] = c;
                triangles[t2++] = d;
            }
        }

        mesh.indexFormat = vertices.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
    }
}
