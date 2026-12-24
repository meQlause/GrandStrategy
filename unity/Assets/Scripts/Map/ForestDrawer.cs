using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class ForestDrawer
    {
        private const int KindCount = 2;

        private readonly KitAssets _assets;
        private readonly Material[] _materials = new Material[KindCount];
        private readonly List<ForestTileView> _views = new List<ForestTileView>();
        private readonly float _nearScale;
        private readonly CivilWoods _woods;
        private int _triangles;

        public ForestDrawer(KitAssets assets, Transform parent, KitProfile profile)
        {
            _assets = assets;
            _nearScale = profile.lod0Scale;
            _woods = new CivilWoods(assets, UnitStyleConfig.Load());
            for (int kind = 0; kind < KindCount; kind++)
            {
                _materials[kind] = assets.CreateForestMaterial(kind == 1);
            }

            for (int index = 0; index < profile.maxTiles; index++)
            {
                _views.Add(new ForestTileView(parent));
            }
        }

        public int TriangleCount()
        {
            return _triangles;
        }

        public void Fill(List<ForestTile> tiles, KitScaleLevel level, float scale, float keep)
        {
            ApplyLevel(scale, keep);
            float nearSq = level.lod0Distance * _nearScale;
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
            CivilWood wood = _woods.Find(tile.Group);
            if (wood != null)
            {
                Mesh clumps = isNear ? wood.Near : wood.Far;
                Material leaves = isNear ? wood.NearMaterial : wood.FarMaterial;
                view.Show(new Vector3(tile.X, 0f, tile.Z), scale, clumps, leaves);
                _triangles += (int)(clumps.GetIndexCount(0) / 3);
                return;
            }

            int kind = _assets.ForestGroups.IsPlantation(tile.Group) ? 1 : 0;
            Mesh mesh = isNear ? _assets.ForestLod0[tile.Group] : _assets.ForestLod1[tile.Group];
            view.Show(new Vector3(tile.X, 0f, tile.Z), scale, mesh, _materials[kind]);
            _triangles += mesh != null ? (int)(mesh.GetIndexCount(0) / 3) : 0;
        }

        private void ApplyLevel(float scale, float keep)
        {
            ForestKitConfig forest = _assets.Config.forest;
            Shader.SetGlobalFloat("_ScatterShore", forest.shoreUnits);
            Shader.SetGlobalFloat("_ScatterKeep", keep);
            foreach (Material material in _materials)
            {
                material.SetFloat("_SnapSize", forest.snapKit * scale);
                material.SetFloat("_ShoreMin", forest.shoreUnits);
                material.SetFloat("_BaseFade", forest.baseFadeKit * scale);
                Vector4 range = material.GetVector("_CoverRange");
                material.SetVector("_CoverRange", new Vector4(range.x, range.y, keep, 0f));
            }
        }
    }
}
