using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class NatureGround
    {
        private const int BroadSalt = 7;
        private const int FineSalt = 8;
        private const float BroadScale = 3.6f;
        private const float FineScale = 12f;
        private const float BroadWave = 0.28f;
        private const float FineWave = 0.19f;
        private const float SoftEdge = 0.11f;

        private readonly ICityGround _ground;
        private readonly CityNatureConfig _config;
        private readonly HashSet<Vector2Int> _roads = new HashSet<Vector2Int>();

        public NatureGround(ICityGround ground, CityNatureConfig config)
        {
            _ground = ground;
            _config = config;
        }

        public void AddRoads(RouteBook routes, Rect window, CityJob job)
        {
            foreach (CityRoute route in routes.Near(window))
            {
                if (CityRoads.IsAlive(route, _ground, job))
                {
                    routes.LineOf(route).ForEach(spot => _roads.Add(CellOf(spot)));
                }
            }
        }

        public bool IsRoad(Vector2 spot)
        {
            Vector2Int cell = CellOf(spot);
            for (int side = 0; side < 9; side++)
            {
                if (_roads.Contains(cell + new Vector2Int((side % 3) - 1, (side / 3) - 1)))
                {
                    return true;
                }
            }

            return false;
        }

        public float ClearAt(Vector2 spot, CityScene scene)
        {
            float late = CityHash.Rise(_config.regrowFrom, _config.regrowTo, scene.Stage);
            float limit = scene.Clear * (scene.FarmTier >= _config.regrowTier ? 1f - (_config.regrow * late) : 1f);
            float wave = (CityHash.Noise(spot * BroadScale, BroadSalt) - 0.5f) * BroadWave;
            wave += (CityHash.Noise(spot * FineScale, FineSalt) - 0.5f) * FineWave;
            return CityHash.Rise(-SoftEdge, SoftEdge, limit - _ground.CostAt(spot) - wave);
        }

        private Vector2Int CellOf(Vector2 spot)
        {
            return new Vector2Int(
                Mathf.FloorToInt(spot.x / _config.roadGap),
                Mathf.FloorToInt(spot.y / _config.roadGap)
            );
        }
    }
}
