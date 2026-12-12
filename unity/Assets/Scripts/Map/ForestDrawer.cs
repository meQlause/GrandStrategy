using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class ForestDrawer
    {
        private const int KindCount = 2;

        private readonly KitAssets _assets;
        private readonly Material[] _materials = new Material[KindCount];
        private readonly Material[] _floors = new Material[KindCount];
        private readonly List<ForestTileView> _views = new List<ForestTileView>();
        private int _triangles;

        public ForestDrawer(KitAssets assets, Transform parent, int capacity)
        {
            _assets = assets;
            ForestKitConfig forest = assets.Config.forest;
            Mesh floorMesh = DecalGrid.Create(forest.tileKit * 0.5f, forest.floor.grid);
            for (int kind = 0; kind < KindCount; kind++)
            {
                _materials[kind] = assets.CreateForestMaterial(kind == 1);
                _floors[kind] = assets.CreateForestDecalMaterial(kind == 1);
            }

            for (int index = 0; index < capacity; index++)
            {
                _views.Add(new ForestTileView(parent, floorMesh));
            }
        }

        public int TriangleCount()
        {
            return _triangles;
        }

        public void Fill(List<ForestTile> tiles, KitScaleLevel level, float scale, KitProfile profile)
        {
            ApplyLevel(level, scale, profile);
            float nearSq = level.lod0Distance * profile.lod0Scale;
            nearSq *= nearSq;
            _triangles = 0;
            for (int index = 0; index < _views.Count; index++)
            {
                if (index >= tiles.Count)
                {
                    _views[index].Hide();
                    continue;
                }

                ShowTile(_views[index], tiles[index], scale, tiles[index].DistSq < nearSq);
            }
        }

        private void ShowTile(ForestTileView view, ForestTile tile, float scale, bool isNear)
        {
            int kind = _assets.ForestGroups.IsPlantation(tile.Group) ? 1 : 0;
            Mesh mesh = isNear ? _assets.ForestLod0[tile.Group] : _assets.ForestLod1[tile.Group];
            view.Show(new Vector3(tile.X, 0f, tile.Z), scale, mesh, _materials[kind], _floors[kind]);
            _triangles += mesh != null ? (int)(mesh.GetIndexCount(0) / 3) : 0;
        }

        private void ApplyLevel(KitScaleLevel level, float scale, KitProfile profile)
        {
            ForestKitConfig forest = _assets.Config.forest;
            float keep = level.keep * profile.keepScale;
            foreach (Material material in _materials)
            {
                material.SetFloat("_SnapSize", forest.snapKit * scale);
                material.SetFloat("_BaseFade", forest.baseFadeKit * scale);
                Vector4 range = material.GetVector("_CoverRange");
                material.SetVector("_CoverRange", new Vector4(range.x, range.y, keep, 0f));
            }
        }
    }
}
