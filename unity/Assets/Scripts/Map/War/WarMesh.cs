using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GS.Unity.Map
{
    internal sealed class WarMesh
    {
        private static readonly Bounds Everywhere = new Bounds(Vector3.zero, Vector3.one * 1000f);

        private readonly List<Vector3> _positions = new List<Vector3>();
        private readonly List<Vector4> _shapes = new List<Vector4>();
        private readonly List<Vector4> _sizes = new List<Vector4>();
        private readonly List<Vector4> _colors = new List<Vector4>();
        private readonly List<int> _triangles = new List<int>();
        private readonly Mesh _mesh;
        private readonly Material _material;

        public WarMesh(string name, string shader)
        {
            _mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32 };
            _mesh.MarkDynamic();
            _material = new Material(Resources.Load<Shader>("Map/" + shader));
        }

        public int Count => _positions.Count;

        public void Clear()
        {
            _positions.Clear();
            _shapes.Clear();
            _sizes.Clear();
            _colors.Clear();
            _triangles.Clear();
        }

        public int Add(Vector3 position, Vector4 color, Vector4 shape, Vector4 size)
        {
            _positions.Add(position);
            _colors.Add(color);
            _shapes.Add(shape);
            _sizes.Add(size);
            return _positions.Count - 1;
        }

        public void Triangle(int first, int second, int third)
        {
            _triangles.Add(first);
            _triangles.Add(second);
            _triangles.Add(third);
        }

        public void Quad(int first)
        {
            Triangle(first, first + 2, first + 1);
            Triangle(first + 1, first + 2, first + 3);
        }

        public void Upload()
        {
            _mesh.Clear();
            _mesh.SetVertices(_positions);
            _mesh.SetUVs(0, _shapes);
            _mesh.SetUVs(1, _sizes);
            _mesh.SetUVs(2, _colors);
            _mesh.SetTriangles(_triangles, 0, false);
            _mesh.bounds = Everywhere;
        }

        public void Draw()
        {
            if (_triangles.Count > 0)
            {
                Graphics.DrawMesh(_mesh, Matrix4x4.identity, _material, 0, null, 0, null, false, false);
            }
        }
    }
}
