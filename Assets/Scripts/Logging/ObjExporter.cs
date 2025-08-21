using UnityEngine;
using System.IO;
using System.Text;

public static class ObjExporter
{
    public static void Export(GameObject go, string filePath)
    {
        StringBuilder sb = new StringBuilder();

        MeshFilter[] meshFilters = go.GetComponentsInChildren<MeshFilter>();

        int vertexOffset = 0;

        foreach (MeshFilter mf in meshFilters)
        {
            Mesh mesh = mf.sharedMesh;
            if (mesh == null) continue;

            Transform t = mf.transform;

            sb.Append($"g {t.name}\n");

            foreach (Vector3 v in mesh.vertices)
            {
                Vector3 wv = t.TransformPoint(v);
                sb.AppendFormat("v {0:F4} {1:F4} {2:F4}\n", wv.x, wv.y, wv.z);
            }

            foreach (Vector3 vn in mesh.normals)
            {
                Vector3 wvn = t.TransformDirection(vn);
                sb.AppendFormat("vn {0:F4} {1:F4} {2:F4}\n", wvn.x, wvn.y, wvn.z);
            }

            foreach (Vector2 uv in mesh.uv)
            {
                sb.AppendFormat("vt {0:F4} {1:F4}\n", uv.x, uv.y);
            }

            for (int i = 0; i < mesh.subMeshCount; i++)
            {
                int[] triangles = mesh.GetTriangles(i);
                for (int j = 0; j < triangles.Length; j += 3)
                {
                    sb.AppendFormat("f {0}/{0}/{0} {1}/{1}/{1} {2}/{2}/{2}\n",
                        triangles[j + 0] + 1 + vertexOffset,
                        triangles[j + 1] + 1 + vertexOffset,
                        triangles[j + 2] + 1 + vertexOffset);
                }
            }

            vertexOffset += mesh.vertexCount;
        }

        File.WriteAllText(filePath, sb.ToString());
    }
}
