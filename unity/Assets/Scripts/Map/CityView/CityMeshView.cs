using UnityEngine;
using UnityEngine.Rendering;

namespace GS.Unity.Map
{
    internal sealed class CityMeshView
    {
        private const float BoundsLift = 0.5f;

        private static readonly VertexAttributeDescriptor[] Layout =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
            new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.UNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 2),
        };

        private const MeshUpdateFlags Quiet =
            MeshUpdateFlags.DontValidateIndices
            | MeshUpdateFlags.DontRecalculateBounds
            | MeshUpdateFlags.DontNotifyMeshUsers;

        private GameObject _root;
        private Mesh _mesh;

        public void Show(CityMesh source, Transform parent, Material material)
        {
            Close();
            if (source.Indices.Count == 0)
            {
                return;
            }

            _mesh = Upload(source);
            _root = new GameObject("CityChunk", typeof(MeshFilter), typeof(MeshRenderer));
            _root.transform.SetParent(parent, false);
            _root.GetComponent<MeshFilter>().sharedMesh = _mesh;
            MeshRenderer renderer = _root.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        public void SetVisible(bool isVisible)
        {
            if (_root != null && _root.activeSelf != isVisible)
            {
                _root.SetActive(isVisible);
            }
        }

        public void Close()
        {
            if (_root != null)
            {
                Object.Destroy(_root);
                Object.Destroy(_mesh);
                _root = null;
                _mesh = null;
            }
        }

        private static Mesh Upload(CityMesh source)
        {
            var mesh = new Mesh();
            int vertices = source.Vertices.Count;
            int indices = source.Indices.Count;
            mesh.SetVertexBufferParams(vertices, Layout);
            mesh.SetVertexBufferData(source.Vertices, 0, 0, vertices, 0, Quiet);
            mesh.SetIndexBufferParams(indices, IndexFormat.UInt32);
            mesh.SetIndexBufferData(source.Indices, 0, 0, indices, Quiet);
            Bounds bounds = BoundsOf(source);
            mesh.SetSubMesh(0, new SubMeshDescriptor(0, indices) { bounds = bounds, vertexCount = vertices }, Quiet);
            mesh.bounds = bounds;
            mesh.UploadMeshData(true);
            return mesh;
        }

        private static Bounds BoundsOf(CityMesh source)
        {
            var bounds = new Bounds(source.Vertices[0].Position, Vector3.zero);
            for (int index = 0; index < source.Vertices.Count; index += 4)
            {
                bounds.Encapsulate(source.Vertices[index].Position);
            }

            bounds.Expand(BoundsLift);
            return bounds;
        }
    }
}
