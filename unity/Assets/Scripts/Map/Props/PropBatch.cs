using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GS.Unity.Map
{
    internal sealed class PropBatch
    {
        private const int ChunkSize = 1023;
        private const int MostLists = 512;

        private readonly Dictionary<(PropMesh, Material), List<Matrix4x4>> _lists =
            new Dictionary<(PropMesh, Material), List<Matrix4x4>>();
        private readonly Matrix4x4[] _chunk = new Matrix4x4[ChunkSize];
        private readonly ViewCull _cull;
        private readonly List<Matrix4x4>[] _buckets = { new(), new(), new() };
        private Camera _camera;

        public PropBatch(ViewCull cull)
        {
            _cull = cull;
        }

        public float Margin { get; set; }
        public int Count { get; private set; }
        public int Triangles { get; private set; }
        public int DrawnTriangles { get; private set; }

        public bool IsSeen(Vector3 point)
        {
            return _cull.Sees(point, Margin);
        }

        public void Clear()
        {
            if (_lists.Count > MostLists)
            {
                _lists.Clear();
            }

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

            list.Add(mesh.Skin == null ? world * mesh.Pre : world);
            Count++;
            Triangles += mesh.Triangles;
        }

        public void Draw()
        {
            DrawnTriangles = 0;
            foreach (KeyValuePair<(PropMesh, Material), List<Matrix4x4>> item in _lists)
            {
                if (item.Key.Item1.Skin == null)
                {
                    DrawList(item.Key.Item1, item.Key.Item2, item.Value);
                }
                else
                {
                    DrawSkinned(item.Key.Item1.Skin, item.Key.Item2, item.Value);
                }
            }
        }

        private void DrawSkinned(IPropSkin skin, Material kit, List<Matrix4x4> list)
        {
            if (list.Count == 0)
            {
                return;
            }

            SortByLod(skin, list);
            for (int lod = 0; lod < _buckets.Length; lod++)
            {
                if (_buckets[lod].Count > 0)
                {
                    DrawBody(skin.Body(lod, kit), _buckets[lod]);
                }
            }
        }

        private void DrawBody(PropBody body, List<Matrix4x4> worlds)
        {
            for (int index = 0; index < worlds.Count; index++)
            {
                worlds[index] *= body.Mesh.Pre;
            }

            DrawList(body.Mesh, body.Material, worlds);
        }

        private void SortByLod(IPropSkin skin, List<Matrix4x4> list)
        {
            _camera = _camera != null ? _camera : Camera.main;
            var view = new LodView(_camera);
            foreach (List<Matrix4x4> bucket in _buckets)
            {
                bucket.Clear();
            }

            foreach (Matrix4x4 world in list)
            {
                _buckets[skin.LodAt(world, view)].Add(world);
            }
        }

        private void DrawList(PropMesh mesh, Material material, List<Matrix4x4> list)
        {
            int filled = 0;
            foreach (Matrix4x4 world in list)
            {
                if (!IsSeen(new Vector3(world.m03, world.m13, world.m23)))
                {
                    continue;
                }

                _chunk[filled++] = world;
                if (filled == ChunkSize)
                {
                    Flush(mesh, material, filled);
                    filled = 0;
                }
            }

            Flush(mesh, material, filled);
        }

        private void Flush(PropMesh mesh, Material material, int count)
        {
            if (count == 0)
            {
                return;
            }

            DrawnTriangles += mesh.Triangles * count;
            Graphics.DrawMeshInstanced(mesh.Mesh, 0, material, _chunk, count, null, ShadowCastingMode.Off, false);
        }
    }
}
