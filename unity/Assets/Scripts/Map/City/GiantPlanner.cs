using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class GiantPlanner
    {
        private const int SizeSalt = 41;
        private const int RankSalt = 42;
        private const int GapSalt = 43;
        private const int AgeSalt = 44;
        private const int LookSalt = 45;
        private const int Lead = 6;
        private const int Stride = 5;
        private const int Corners = 8;
        private const float CostShare = 0.6f;

        private readonly CityPlot _plot;
        private readonly CityGiantConfig _config;

        public GiantPlanner(CityPlot plot)
        {
            _plot = plot;
            _config = plot.Config.giants;
        }

        public List<GiantSite> Find(IEnumerable<CityStreet> streets, float roadHalf)
        {
            var wishes = new List<GiantSite>();
            foreach (CityStreet street in streets.Where(item => item.Kind != StreetKind.Local))
            {
                for (int index = Lead; index < street.Line.Count - Lead; index += Stride)
                {
                    Vector2 heading = CityLine.HeadingAt(street.Line, index);
                    Offer(wishes, street.Line[index], heading, roadHalf);
                    Offer(wishes, street.Line[index], -heading, roadHalf);
                }
            }

            var sites = new List<GiantSite>();
            foreach (GiantSite wish in wishes.OrderBy(item => item.Rank))
            {
                float gap = _config.spacing + (_config.spacingJitter * CityHash.At(wish.Spot, GapSalt));
                if (sites.Count < _config.max && sites.All(item => (item.Spot - wish.Spot).magnitude > gap))
                {
                    wish.Order = sites.Count + _plot.Metro.Index;
                    sites.Add(wish);
                }
            }

            return sites;
        }

        private void Offer(List<GiantSite> wishes, Vector2 road, Vector2 heading, float roadHalf)
        {
            float radius = Mathf.Lerp(_config.sizeLow, _config.sizeHigh, CityHash.At(road, SizeSalt));
            Vector2 spot = road + (CityLine.Side(heading) * (radius + roadHalf));
            float cost = _plot.Ground.CostAt(spot);
            if (cost > _config.reachMax || !_plot.Seam.IsInside(spot))
            {
                return;
            }

            var site = new GiantSite(spot, heading, radius)
            {
                Cost = cost,
                Rank = (cost * CostShare) + (_config.jitter * CityHash.At(spot, RankSalt)),
                Age = CityHash.At(spot, AgeSalt),
                Look = CityHash.At(spot, LookSalt),
                Seat = _plot.Ground.SeatAt(spot),
            };
            if (IsLevel(site))
            {
                wishes.Add(site);
            }
        }

        private bool IsLevel(GiantSite site)
        {
            site.Low = float.MaxValue;
            for (int corner = 0; corner < Corners; corner++)
            {
                Vector2 spot = site.Spot + (CityLine.Turn(corner * 2f * Mathf.PI / Corners) * site.Radius);
                if (_plot.Ground.CoastAt(spot) < _plot.Config.lots.shore)
                {
                    return false;
                }

                float height = Mathf.Max(0f, _plot.Ground.HeightAt(spot));
                site.Low = Mathf.Min(site.Low, height);
                site.High = Mathf.Max(site.High, height);
            }

            return site.High - site.Low < _config.span;
        }
    }

    internal sealed class GiantSite
    {
        public GiantSite(Vector2 spot, Vector2 axis, float radius)
        {
            Spot = spot;
            Axis = axis;
            Radius = radius;
        }

        public Vector2 Spot { get; }
        public Vector2 Axis { get; }
        public float Radius { get; }
        public float Cost { get; set; }
        public float Rank { get; set; }
        public float Age { get; set; }
        public float Look { get; set; }
        public int Order { get; set; }
        public int Seat { get; set; }
        public float Low { get; set; }
        public float High { get; set; }

        public bool Covers(Vector2 spot) => (spot - Spot).sqrMagnitude < Radius * Radius;
    }
}
