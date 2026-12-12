using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class ForestLayer
    {
        private readonly KitConfig _config;
        private readonly KitProfile _profile;
        private readonly ForestPlanner _planner;
        private readonly ForestDrawer _drawer;
        private readonly List<ForestTile> _tiles = new List<ForestTile>();

        public ForestLayer(KitAssets assets, ForestField field, PropGrounding grounding, Transform parent)
        {
            _config = assets.Config;
            _profile = KitLevels.PickProfile(_config.forest.profiles, ProfileMode.IsMobile);
            _planner = new ForestPlanner(_config.forest, assets.ForestGroups, field, grounding)
            {
                MaxTiles = _profile.maxTiles,
            };
            _drawer = new ForestDrawer(assets, parent, _profile);
        }

        public int TileCount => _tiles.Count;

        internal void Refresh(ViewCull cull, Vector3 target, float zoom)
        {
            KitScaleLevel level = _config.forest.levels[KitLevels.Pick(_config.forest.levels, zoom)];
            float scale = _planner.ScaleFor(cull.Padded, level.scale);
            float keep = level.keep * _profile.keepScale * _planner.DensityFor(cull.Padded, scale);
            _tiles.Clear();
            if (keep > 0f)
            {
                _planner.Plan(cull, target, scale, _tiles);
            }

            _drawer.Fill(_tiles, level, scale, keep);
        }

        public void Clear()
        {
            _tiles.Clear();
            _drawer.Fill(_tiles, _config.forest.levels[0], _config.forest.levels[0].scale, 0f);
        }

        public int TriangleCount()
        {
            return _drawer.TriangleCount();
        }
    }
}
