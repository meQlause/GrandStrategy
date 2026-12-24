using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace GS.Unity.Map
{
    internal sealed class FxPool
    {
        private const float StreakTime = 0.06f;
        private const float FlatLift = 0.003f;
        private const MeshUpdateFlags Quiet =
            MeshUpdateFlags.DontRecalculateBounds
            | MeshUpdateFlags.DontValidateIndices
            | MeshUpdateFlags.DontNotifyMeshUsers;

        private static readonly VertexAttributeDescriptor[] Layout =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.Float32, 4),
        };

        private readonly FxParticle[] _particles;
        private readonly FxVertex[] _vertices;
        private readonly Mesh _mesh;
        private readonly Material _material;
        private Vector3 _right;
        private Vector3 _rise;
        private Vector3 _toward;

        public FxPool(int capacity)
        {
            _particles = new FxParticle[capacity];
            _vertices = new FxVertex[capacity * 4];
            _mesh = new Mesh { name = "WarFx" };
            _mesh.MarkDynamic();
            _mesh.SetVertexBufferParams(_vertices.Length, Layout);
            _mesh.SetIndexBufferParams(capacity * 6, IndexFormat.UInt16);
            _mesh.SetIndexBufferData(Indices(capacity), 0, 0, capacity * 6, Quiet);
            _mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 1000f);
            _material = new Material(Resources.Load<Shader>("Map/AtlasWarFx"));
            _material.SetTexture("_NoiseTex", Resources.Load<Texture2D>("Map/water_foam_noise"));
        }

        public int Count { get; private set; }

        public void Clear() => Count = 0;

        public void Add(FxParticle particle)
        {
            particle.Seed = Random.value;
            int slot = Count < _particles.Length ? Count++ : Random.Range(0, _particles.Length);
            _particles[slot] = particle;
        }

        public void Step(float delta)
        {
            int slot = 0;
            while (slot < Count)
            {
                if (_particles[slot].Step(delta))
                {
                    slot++;
                }
                else
                {
                    _particles[slot] = _particles[--Count];
                }
            }
        }

        public void Draw(Transform view)
        {
            if (Count == 0)
            {
                return;
            }

            _right = view.right;
            _rise = view.up;
            _toward = -view.forward;
            for (int slot = 0; slot < Count; slot++)
            {
                Build(ref _particles[slot], slot * 4);
            }

            _mesh.SetVertexBufferData(_vertices, 0, 0, Count * 4, 0, Quiet);
            _mesh.SetSubMesh(0, new SubMeshDescriptor(0, Count * 6), Quiet);
            Graphics.DrawMesh(_mesh, Matrix4x4.identity, _material, 0, null, 0, null, false, false);
        }

        private void Build(ref FxParticle particle, int first)
        {
            float size = particle.Size;
            Vector3 center = particle.Position;
            Vector3 across;
            Vector3 along;
            if (particle.Kind == FxKind.Streak)
            {
                across = particle.Velocity * (StreakTime * 0.5f);
                along = Vector3.Cross(across, _toward).normalized * size;
            }
            else if (particle.Kind == FxKind.Ring || particle.Kind == FxKind.Foam)
            {
                across = Vector3.right * size;
                along = Vector3.forward * size;
                center.y += FlatLift;
            }
            else
            {
                float turn = particle.Turn;
                across = (_right * Mathf.Cos(turn) + _rise * Mathf.Sin(turn)) * size;
                along = (_rise * Mathf.Cos(turn) - _right * Mathf.Sin(turn)) * size;
                center += _toward * (size * 0.6f);
            }

            Vector4 color = particle.Color;
            color.w = particle.Alpha;
            var state = new Vector4((float)particle.Kind, particle.Share, particle.Seed, 0f);
            _vertices[first] = new FxVertex(center - across - along, new Vector2(-1f, -1f), color, state);
            _vertices[first + 1] = new FxVertex(center + across - along, new Vector2(1f, -1f), color, state);
            _vertices[first + 2] = new FxVertex(center + across + along, new Vector2(1f, 1f), color, state);
            _vertices[first + 3] = new FxVertex(center - across + along, new Vector2(-1f, 1f), color, state);
        }

        private static ushort[] Indices(int capacity)
        {
            var indices = new ushort[capacity * 6];
            for (int slot = 0; slot < capacity; slot++)
            {
                int first = slot * 4;
                indices[slot * 6] = (ushort)first;
                indices[slot * 6 + 1] = (ushort)(first + 2);
                indices[slot * 6 + 2] = (ushort)(first + 1);
                indices[slot * 6 + 3] = (ushort)first;
                indices[slot * 6 + 4] = (ushort)(first + 3);
                indices[slot * 6 + 5] = (ushort)(first + 2);
            }

            return indices;
        }

        [StructLayout(LayoutKind.Sequential)]
        private readonly struct FxVertex
        {
            private readonly Vector3 _position;
            private readonly Vector2 _disc;
            private readonly Vector4 _color;
            private readonly Vector4 _state;

            public FxVertex(Vector3 position, Vector2 disc, Vector4 color, Vector4 state)
            {
                _position = position;
                _disc = disc;
                _color = color;
                _state = state;
            }
        }
    }
}
