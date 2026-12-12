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
            _profile = KitLevels.PickProfile(_config.forest.profiles, Application.isMobilePlatform);
            _planner = new ForestPlanner(_config.forest, assets.ForestGroups, field, grounding)
            {
                MaxTiles = _profile.maxTiles,
            };
            _drawer = new ForestDrawer(assets, parent, _profile.maxTiles);
        }

        public int TileCount => _tiles.Count;

        public void Refresh(Camera view, Vector3 target, float zoom)
        {
            KitScaleLevel level = _config.forest.levels[KitLevels.Pick(_config.forest.levels, zoom)];
            _planner.Plan(view, target, level, _tiles);
            _drawer.Fill(_tiles, level, _profile);
        }

        public void Clear()
        {
            _tiles.Clear();
            _drawer.Fill(_tiles, _config.forest.levels[0], _profile);
        }

        public int TriangleCount()
        {
            return _drawer.TriangleCount();
        }
    }
}
