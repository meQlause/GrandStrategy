using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class WorldCityGround : ICityGround
    {
        private readonly TerrainSurface _surface;
        private readonly LandMask _mask;
        private readonly ForestField _forest;
        private readonly WarGrid _grid;
        private readonly ushort[] _costs;
        private readonly ushort[] _seats;
        private readonly float _costScale;

        public WorldCityGround(WorldMap25D map, ForestField forest, LandGrowth land)
        {
            _surface = map.Surface;
            _mask = map.Land;
            _forest = forest;
            _grid = land.Grid;
            _costs = land.Plan.Costs;
            _seats = land.Plan.Seats.Cells;
            _costScale = land.CostScale / ushort.MaxValue;
        }

        public float HeightAt(Vector2 spot) => _surface.HeightAt(spot.x, spot.y);

        public float CoastAt(Vector2 spot) => _mask.CoastDistance(spot.x, spot.y);

        public int SeatAt(Vector2 spot) => _seats[_grid.CellAt(spot)];

        public float CostAt(Vector2 spot)
        {
            float gridX = ((spot.x / WorldMap25D.MapWidth) + 0.5f) * _grid.Width;
            float gridY = ((spot.y / WorldMap25D.MapHeight) + 0.5f) * _grid.Height;
            gridX = Mathf.Clamp(gridX - 0.5f, 0f, _grid.Width - 1.001f);
            gridY = Mathf.Clamp(gridY - 0.5f, 0f, _grid.Height - 1.001f);
            int col = (int)gridX;
            int row = (int)gridY;
            int cell = (row * _grid.Width) + col;
            float low = Mathf.Lerp(_costs[cell], _costs[cell + 1], gridX - col);
            float high = Mathf.Lerp(_costs[cell + _grid.Width], _costs[cell + _grid.Width + 1], gridX - col);
            return Mathf.Lerp(low, high, gridY - row) * _costScale;
        }

        public Vector2 CoverAt(Vector2 spot)
        {
            Color32 cover = _forest.At(spot.x, spot.y);
            return new Vector2(cover.r, cover.b) / byte.MaxValue;
        }
    }
}
