using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GS.Unity.Map
{
    internal sealed class PropBatch
    {
        private const int ChunkSize = 1023;

        private readonly Dictionary<(PropMesh, Material), List<Matrix4x4>> _lists =
            new Dictionary<(PropMesh, Material), List<Matrix4x4>>();
        private readonly Matrix4x4[] _chunk = new Matrix4x4[ChunkSize];

        public int Count { get; private set; }
        public int Triangles { get; private set; }

        public void Clear()
        {
            foreach (List<Matrix4x4> list in _lists.Values)
            {
                list.Clear();
            }

            Count = 0;
            Triangles = 0;
        }

        public void Add(PropMesh mesh, Material material, Matrix4x4 world)
        {
            var key = (mesh, material);
            if (!_lists.TryGetValue(key, out List<Matrix4x4> list))
            {
                list = new List<Matrix4x4>();
                _lists[key] = list;
            }

            list.Add(world * mesh.Pre);
            Count++;
            Triangles += mesh.Triangles;
        }

        public void Draw()
        {
            foreach (KeyValuePair<(PropMesh, Material), List<Matrix4x4>> item in _lists)
            {
                for (int start = 0; start < item.Value.Count; start += ChunkSize)
                {
                    int count = Mathf.Min(ChunkSize, item.Value.Count - start);
                    item.Value.CopyTo(start, _chunk, 0, count);
                    Graphics.DrawMeshInstanced(
                        item.Key.Item1.Mesh,
                        0,
                        item.Key.Item2,
                        _chunk,
                        count,
                        null,
                        ShadowCastingMode.Off,
                        false
                    );
                }
            }
        }
    }
}
