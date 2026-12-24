using GS.Shapes;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ForgeCast
    {
        private const float SlotStep = 32f;

        private Vector3[] _places;
        private Vector3[] _normals;
        private Color32[] _marks;
        private ushort[] _corners;
        private Bounds _bounds;

        public int Vertices => _places.Length;

        public static ForgeCast From(ShapeMesh source)
        {
            int count = source.Vertices.Count;
            var cast = new ForgeCast
            {
                _places = new Vector3[count],
                _normals = new Vector3[count],
                _marks = new Color32[count],
                _corners = new ushort[source.Triangles.Count],
            };
            for (int index = 0; index < count; index++)
            {
                cast.Put(index, source.Vertices[index]);
            }

            for (int index = 0; index < cast._corners.Length; index += 3)
            {
                cast._corners[index] = (ushort)source.Triangles[index];
                cast._corners[index + 1] = (ushort)source.Triangles[index + 2];
                cast._corners[index + 2] = (ushort)source.Triangles[index + 1];
            }

            return cast;
        }

        public static Vector3 Turned(System.Numerics.Vector3 place) => new Vector3(place.X, place.Z, place.Y);

        public PropMesh Upload(string name, float length)
        {
            var mesh = new Mesh { name = name };
            mesh.SetVertices(_places);
            mesh.SetNormals(_normals);
            mesh.SetColors(_marks);
            mesh.SetTriangles(_corners, 0, false);
            mesh.bounds = _bounds;
            mesh.UploadMeshData(true);
            float scale = length / Mathf.Max(_bounds.size.x, _bounds.size.z, 0.0001f);
            return new PropMesh(mesh, Matrix4x4.Scale(Vector3.one * scale));
        }

        private void Put(int index, ShapeVertex vertex)
        {
            _places[index] = Turned(vertex.Position);
            _normals[index] = Turned(vertex.Normal);
            _marks[index] = new Color32(
                (byte)(vertex.Skin.Slot * SlotStep),
                (byte)(vertex.Skin.Team * byte.MaxValue),
                (byte)(vertex.Skin.Edge * byte.MaxValue),
                (byte)(vertex.Shade * byte.MaxValue)
            );
            if (index == 0)
            {
                _bounds = new Bounds(_places[0], Vector3.zero);
            }

            _bounds.Encapsulate(_places[index]);
        }
    }
}
