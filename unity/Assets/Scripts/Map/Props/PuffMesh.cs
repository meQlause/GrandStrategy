using UnityEngine;

namespace GS.Unity.Map
{
    internal static class PuffMesh
    {
        public static PropMesh Create(Color color)
        {
            var mesh = new Mesh
            {
                name = "Puff",
                vertices = new[]
                {
                    new Vector3(-1f, -1f, 0f),
                    new Vector3(1f, -1f, 0f),
                    new Vector3(1f, 1f, 0f),
                    new Vector3(-1f, 1f, 0f),
                },
                uv = new[] { new Vector2(-1f, -1f), new Vector2(1f, -1f), new Vector2(1f, 1f), new Vector2(-1f, 1f) },
                colors = new[] { color, color, color, color },
                triangles = new[] { 0, 2, 1, 0, 3, 2 },
            };
            mesh.RecalculateBounds();
            return new PropMesh(mesh, Matrix4x4.identity);
        }
    }
}
