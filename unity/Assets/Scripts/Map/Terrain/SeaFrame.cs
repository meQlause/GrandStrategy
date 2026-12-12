using UnityEngine;

namespace GS.Unity.Map
{
    public static class SeaFrame
    {
        public static void Build(Transform parent, float extent)
        {
            float halfW = WorldMap25D.MapWidth * 0.5f;
            float halfH = WorldMap25D.MapHeight * 0.5f;
            float outW = halfW + extent;
            float outH = halfH + extent;
            var go = new GameObject("SeaFrame", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = BuildRing(halfW, halfH, outW, outH);
            var material = new Material(Resources.Load<Shader>("Map/AtlasOcean3D"));
            material.SetFloat("_SeaFrame", 1f);
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        private static Mesh BuildRing(float halfW, float halfH, float outW, float outH)
        {
            var verts = new[]
            {
                new Vector3(-outW, 0f, -outH),
                new Vector3(outW, 0f, -outH),
                new Vector3(-outW, 0f, outH),
                new Vector3(outW, 0f, outH),
                new Vector3(-halfW, 0f, -halfH),
                new Vector3(halfW, 0f, -halfH),
                new Vector3(-halfW, 0f, halfH),
                new Vector3(halfW, 0f, halfH),
            };
            var uvs = new Vector2[verts.Length];
            for (int i = 0; i < verts.Length; i++)
            {
                uvs[i] = new Vector2(
                    verts[i].x / WorldMap25D.MapWidth + 0.5f,
                    verts[i].z / WorldMap25D.MapHeight + 0.5f
                );
            }

            var tris = new[] { 0, 4, 1, 1, 4, 5, 2, 3, 6, 3, 7, 6, 0, 2, 4, 2, 6, 4, 1, 5, 3, 3, 5, 7 };
            return new Mesh
            {
                vertices = verts,
                uv = uvs,
                triangles = tris,
            };
        }
    }
}
