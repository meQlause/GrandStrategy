using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class PropMesh
    {
        public PropMesh(Mesh mesh, Matrix4x4 pre, IPropSkin skin = null)
        {
            Skin = skin;
            Mesh = mesh;
            Pre = pre;
            Triangles = mesh != null ? (int)(mesh.GetIndexCount(0) / 3) : 0;
            Bounds = mesh != null ? Transform(mesh.bounds, pre) : new Bounds();
        }

        public Mesh Mesh { get; }
        public Matrix4x4 Pre { get; }
        public IPropSkin Skin { get; }
        public int Triangles { get; }
        public Bounds Bounds { get; }
        public float Radius => Mathf.Max(Bounds.extents.x, Bounds.extents.z);
        public float Height => TryForged(out PropMesh forged) ? forged.Bounds.max.y : Bounds.max.y;

        private bool TryForged(out PropMesh forged)
        {
            forged = null;
            return Skin is ForgeSkin skin && skin.Model.TrySettled(out forged, out _);
        }

        private static Bounds Transform(Bounds source, Matrix4x4 matrix)
        {
            var result = new Bounds(matrix.MultiplyPoint3x4(source.center), Vector3.zero);
            for (int corner = 0; corner < 8; corner++)
            {
                Vector3 sign = new Vector3(
                    (corner & 1) == 0 ? -1f : 1f,
                    (corner & 2) == 0 ? -1f : 1f,
                    (corner & 4) == 0 ? -1f : 1f
                );
                result.Encapsulate(matrix.MultiplyPoint3x4(source.center + Vector3.Scale(source.extents, sign)));
            }

            return result;
        }
    }
}
