using UnityEngine;

namespace GS.Unity.Map
{
    internal static class UnitQuads
    {
        public const float TokenAspect = 0.68f;

        public static PropMesh Shadow() => new PropMesh(Build(-0.5f, 0.5f, true), Matrix4x4.identity);

        public static PropMesh Token() => new PropMesh(Build(0f, 1f, false), Matrix4x4.identity);

        private static Mesh Build(float low, float high, bool isFlat)
        {
            var mesh = new Mesh { name = isFlat ? "UnitShadowQuad" : "UnitTokenQuad" };
            mesh.vertices = new[]
            {
                Point(-0.5f, low, isFlat),
                Point(0.5f, low, isFlat),
                Point(-0.5f, high, isFlat),
                Point(0.5f, high, isFlat),
            };
            mesh.uv = new[] { Vector2.zero, Vector2.right, Vector2.up, Vector2.one };
            mesh.triangles = new[] { 0, 2, 1, 2, 3, 1 };
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Vector3 Point(float across, float along, bool isFlat)
        {
            return isFlat ? new Vector3(across, 0f, along) : new Vector3(across, along, 0f);
        }
    }
}
