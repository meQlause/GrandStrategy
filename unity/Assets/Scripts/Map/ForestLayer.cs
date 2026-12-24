using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class ForestLayer
    {
        private static readonly int CanopyCellId = Shader.PropertyToID("_StyleForestCell");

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

        internal LandGrowth Land
        {
            set => _planner.Land = value;
        }

        internal void Refresh(ViewCull cull, Vector3 target, float zoom)
        {
            ForestKitConfig forest = _config.forest;
            KitScaleLevel level = forest.levels[KitLevels.Pick(forest.levels, zoom)];
            float fade = 1f - Mathf.InverseLerp(forest.fadeFromZoom, forest.fadeToZoom, zoom);
            float keep = level.keep * _profile.keepScale * fade;
            float scale = _planner.ScaleFor(cull.Padded, level.scale);
            _tiles.Clear();
            if (keep > 0f)
            {
                scale = _planner.Plan(cull, target, scale, _tiles);
                Shader.SetGlobalFloat(CanopyCellId, forest.canopyCell * scale);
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
