using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class SurfaceProbe : IDisposable
    {
        private const float RayStartHeight = 20f;
        private const float RayLength = 60f;

        private readonly TerrainSurface _surface;
        private readonly Dictionary<int, GameObject> _colliders = new Dictionary<int, GameObject>();
        private readonly GameObject _root = new GameObject("SurfaceProbe");

        public SurfaceProbe(TerrainSurface surface)
        {
            _surface = surface;
        }

        public float HeightAt(Vector3 point, out bool hit)
        {
            Ensure(point);
            Physics.SyncTransforms();
            var ray = new Ray(new Vector3(point.x, RayStartHeight, point.z), Vector3.down);
            hit = Physics.Raycast(ray, out RaycastHit info, RayLength);
            return hit ? info.point.y : float.NegativeInfinity;
        }

        public void Dispose()
        {
            UnityEngine.Object.DestroyImmediate(_root);
        }

        private void Ensure(Vector3 point)
        {
            int tileU = Mathf.Clamp(
                Mathf.FloorToInt((point.x / WorldMap25D.MapWidth + 0.5f) * HdTileFormat.TilesPerRowAtLevel1),
                0,
                HdTileFormat.TilesPerRowAtLevel1 - 1
            );
            int rowFromBottom = Mathf.Clamp(
                Mathf.FloorToInt((point.z / WorldMap25D.MapHeight + 0.5f) * HdTileFormat.RowsAtLevel1),
                0,
                HdTileFormat.RowsAtLevel1 - 1
            );
            int tileV = HdTileFormat.RowsAtLevel1 - 1 - rowFromBottom;
            int key = HdTileFormat.Key(1, tileU, tileV);
            if (_colliders.ContainsKey(key))
            {
                return;
            }

            var go = new GameObject($"Probe_{tileU}_{tileV}", typeof(MeshCollider));
            go.transform.SetParent(_root.transform, false);
            go.GetComponent<MeshCollider>().sharedMesh = TerrainChunkMesh.BuildLand(
                _surface,
                _surface.Grid,
                new NodeAddress(1, tileU, tileV)
            );
            _colliders[key] = go;
        }
    }
}
