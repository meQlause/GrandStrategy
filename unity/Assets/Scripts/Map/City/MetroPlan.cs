using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class MetroPlan
    {
        private const int WarpSalt = 11;

        private readonly CityMetroConfig _config;
        private readonly ICityGround _ground;
        private readonly List<Metro> _list = new List<Metro>();
        private readonly Dictionary<Vector2Int, List<Metro>> _near = new Dictionary<Vector2Int, List<Metro>>();

        public MetroPlan(ICityGround ground, CityMetroConfig config, IEnumerable<CityCenter> towns)
        {
            _ground = ground;
            _config = config;
            foreach (CityCenter town in towns.OrderByDescending(item => item.Tier))
            {
                Place(town);
            }
        }

        public IReadOnlyList<Metro> List => _list;

        public Metro OwnerOf(Vector2 spot, out float lead)
        {
            Metro best = null;
            float first = _config.radius;
            float second = _config.radius;
            foreach (Metro metro in Around(spot))
            {
                float score = Score(metro, spot);
                if (score < first)
                {
                    second = first;
                    first = score;
                    best = metro;
                }
                else
                {
                    second = Mathf.Min(second, score);
                }
            }

            lead = second - first;
            return best;
        }

        public bool IsOwned(Metro metro, Vector2 spot, float seam)
        {
            return OwnerOf(spot, out float lead) == metro && lead > seam;
        }

        public IEnumerable<Metro> Around(Vector2 spot)
        {
            return _near.TryGetValue(KeyOf(spot), out List<Metro> list) ? list : Enumerable.Empty<Metro>();
        }

        private float Score(Metro metro, Vector2 spot)
        {
            float wave = CityHash.Noise(spot * _config.warpScale, WarpSalt + metro.Index) - 0.5f;
            return (metro.Spot - spot).magnitude - (metro.Tier * _config.tierPull) + (wave * _config.warp);
        }

        private void Place(CityCenter town)
        {
            if (!TrySnap(town.Spot, out Vector2 spot))
            {
                return;
            }

            var center = new CityCenter(spot, town.Tier);
            float join = _config.joinDistance;
            Metro host = Around(spot).FirstOrDefault(item => (item.Spot - spot).sqrMagnitude < join * join);
            if (host != null)
            {
                host.Join(center);
                return;
            }

            var metro = new Metro(_list.Count, center, _config.radius);
            _list.Add(metro);
            Spread(metro);
        }

        private void Spread(Metro metro)
        {
            for (int side = 0; side < 9; side++)
            {
                Vector2Int key = KeyOf(metro.Spot) + new Vector2Int((side % 3) - 1, (side / 3) - 1);
                if (!_near.TryGetValue(key, out List<Metro> list))
                {
                    list = new List<Metro>();
                    _near[key] = list;
                }

                list.Add(metro);
            }
        }

        private Vector2Int KeyOf(Vector2 spot)
        {
            return new Vector2Int(Mathf.FloorToInt(spot.x / _config.radius), Mathf.FloorToInt(spot.y / _config.radius));
        }

        private bool TrySnap(Vector2 wish, out Vector2 spot)
        {
            spot = wish;
            if (IsFit(wish))
            {
                return true;
            }

            float best = float.MaxValue;
            int reach = Mathf.CeilToInt(_config.snapReach / _config.snapStep);
            for (int row = -reach; row <= reach; row++)
            {
                for (int col = -reach; col <= reach; col++)
                {
                    var offset = new Vector2(col, row) * _config.snapStep;
                    if (offset.sqrMagnitude < best && IsFit(wish + offset))
                    {
                        best = offset.sqrMagnitude;
                        spot = wish + offset;
                    }
                }
            }

            return best < float.MaxValue;
        }

        private bool IsFit(Vector2 spot)
        {
            return _ground.CoastAt(spot) >= _config.snapShore
                && CitySlope.SteepAt(_ground, spot) <= _config.snapSteep;
        }
    }
}
